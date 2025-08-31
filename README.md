# inmobiliaria Million

Presentacion del aplicativo web inmobiliariam el cual cuenta con las siguientes partes

## database

para la base de datos dockerisamos una imagen de docker, sobre la raiz del proyecto debemos ejecutar lo siguiente

```console

docker compose build
docker compose up -d

```

cuando la imagen levante podremos verificar en mongo-express por localhost:8081 con las credenciales indicadas en el archivo mongo-init dentro de la carpeta mongodata la estructura y los datos de la base de datos en caso de requerirlo

otra opcion es descargando la extencion de mongo para visual studio code y pegar la url de la base de datos

mongodb://root:changeme@localhost:27017

la imagen de mongo cuenta con persistencia de la informacion en la ruta mongodata/mongo-data

## back-end

para el backend desarrollamos una aplicaicon web en net 8 con c#, usamos la metodologia de desarrollo DDD para estructurar el poryecto con arquitecturas limpias

tenemos 4 capas

Infrastructure
Application
Domain
Api

```c#
    dotnet run
```

para visualizar el swagger y los endpoints podemos dirigirnos al siguiente url 

https://localhost:xxxx/swagger/index.html

el puerto depedera del que levante .net

## front-end

para front usamos react como framework de presentacion

en el .env debemos cambiar el puerto del api ,net en caso de que levante en un puerto diferente

```js
npm run dev

```