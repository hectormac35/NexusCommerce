# Despliegue en Render y Neon (plan gratuito)

> NexusCommerce publicado en internet sin coste, como API real de la tienda [Moncayo Outdoor](https://moncayo-outdoor.vercel.app).

---

## Arquitectura

```
Navegador ──► Moncayo Outdoor (Next.js, Vercel)
                   │  servidor de Next.js (sesión cifrada, BFF)
                   ▼
              nexus-hm35-gateway (YARP, Render)
              ├──► nexus-hm35-catalogo  ──► Neon: nexus_catalogo
              ├──► nexus-hm35-identidad ──► Neon: nexus_identidad
              └──► nexus-hm35-pedidos   ──► Neon: nexus_orders
                         └──► catálogo (precios y existencias)
```

- **Render** ejecuta los cuatro servicios web a partir de sus `Dockerfile`, definidos como código en [`render.yaml`](../render.yaml) (Blueprint).
- **Neon** aloja PostgreSQL: un proyecto con una base de datos por servicio, como en local.
- Cada servicio aplica sus migraciones al arrancar; el catálogo carga los 31 productos de ejemplo y la identidad crea el administrador inicial.

### Limitaciones del plan gratuito, y cómo se resuelven

| Limitación | Solución |
| --- | --- |
| Los servicios se duermen tras 15 minutos sin tráfico y tardan ~1 minuto en despertar. | La tienda despierta la API en cuanto se abre una página de cuenta o checkout, espera hasta 70 s en esas llamadas y avisa de la espera en el botón. El catálogo, si la API está dormida, se sirve con los datos de demostración (idénticos). |
| En el plan gratuito los servicios no reciben tráfico por la red privada de Render. | El gateway y el servicio de pedidos llaman a los demás por su dirección pública `https`. |
| Render no tiene *workers* gratuitos. | El worker de notificaciones y RabbitMQ no se despliegan. La API no los necesita: el outbox del catálogo está desactivado. |
| 750 horas gratis al mes por cuenta. | Como los servicios se duermen cuando nadie los usa, una demo de portfolio queda muy por debajo. |

---

## 1. Bases de datos en Neon

1. Crea una cuenta en [neon.com](https://neon.com) (puedes entrar con GitHub; no pide tarjeta).
2. Crea un proyecto llamado `nexuscommerce` en la región **AWS Europe Central (Frankfurt)**, la misma que los servicios de Render.
3. En **Databases → New database**, crea tres bases de datos: `nexus_catalogo`, `nexus_identidad` y `nexus_orders`.
4. Pulsa **Connect**, **desactiva Connection pooling** (las migraciones van mejor con conexión directa) y apunta el host, el usuario y la contraseña.
5. Escribe las tres cadenas de conexión en formato Npgsql:

```
Host=<host>;Database=nexus_catalogo;Username=<usuario>;Password=<contraseña>;SSL Mode=Require
Host=<host>;Database=nexus_identidad;Username=<usuario>;Password=<contraseña>;SSL Mode=Require
Host=<host>;Database=nexus_orders;Username=<usuario>;Password=<contraseña>;SSL Mode=Require
```

Guárdalas en un gestor de contraseñas: **no las subas al repositorio**.

---

## 2. Servicios en Render

1. Crea una cuenta en [render.com](https://render.com) con GitHub.
2. **New → Blueprint**, conecta el repositorio `hectormac35/NexusCommerce` y elige la rama `main`. Render lee `render.yaml`.
3. Render pide los valores marcados como secretos (`sync: false`):

| Servicio | Variable | Valor |
| --- | --- | --- |
| nexus-hm35-catalogo | `ConnectionStrings__Catalogo` | cadena de `nexus_catalogo` |
| nexus-hm35-identidad | `ConnectionStrings__Identidad` | cadena de `nexus_identidad` |
| nexus-hm35-identidad | `AdministradorInicial__Correo` | correo del administrador |
| nexus-hm35-identidad | `AdministradorInicial__Contrasena` | contraseña fuerte (10+ caracteres, mayúscula, minúscula, número y símbolo) |
| nexus-hm35-pedidos | `ConnectionStrings__OrdersDatabase` | cadena de `nexus_orders` |

4. **Apply**. La primera compilación de cada imagen tarda varios minutos.
5. Comprueba que cada servicio tiene la dirección esperada (`https://nexus-hm35-catalogo.onrender.com`, etc.). Si Render añadió un sufijo porque el nombre estaba ocupado, cambia las direcciones del gateway y de `Servicios__CatalogoUrl` en `render.yaml` y vuelve a desplegar.

La clave de firma de los JWT (`Jwt__Clave`) la genera Render y la comparten los cuatro servicios a través del grupo `nexuscommerce-comun`.

### Comprobación

```bash
curl https://nexus-hm35-gateway.onrender.com/health/live
curl "https://nexus-hm35-gateway.onrender.com/api/catalogo/productos/buscar?genero=Mujer&tamanoPagina=3"
```

La primera llamada puede tardar un minuto si el servicio estaba dormido.

---

## 3. Conectar la tienda (Vercel)

En el proyecto `moncayo-outdoor` de Vercel, **Settings → Environment Variables**:

| Variable | Tipo | Valor |
| --- | --- | --- |
| `NEXUS_API_URL` | Config | `https://nexus-hm35-gateway.onrender.com` |
| `NEXUS_SERVICIOS_DESPERTAR` | Config | `https://nexus-hm35-identidad.onrender.com,https://nexus-hm35-pedidos.onrender.com,https://nexus-hm35-catalogo.onrender.com` |
| `SESSION_SECRET` | Secret | ya configurado (obligatorio con la API) |

Después, **Redeploy**. A partir de ahí, el registro, el inicio de sesión y los pedidos de la tienda se guardan en NexusCommerce.
