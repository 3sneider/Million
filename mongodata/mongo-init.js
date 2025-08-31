db = db.getSiblingDB("inmoviliariam");

db.createUser({
  user: "appuser",
  pwd: "appsecret",
  roles: [{ role: "readWrite", db: "inmoviliariam" }]
});

db.createCollection("owners");
db.createCollection("properties");
db.createCollection("propertyImages");
db.createCollection("propertyTraces");
