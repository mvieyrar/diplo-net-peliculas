# Peliculas

Es un ejemplo clásico pero que contiene elementos susficientas para cubrir temas como arquitectura, patrones de diseños, buenas practicas.
Manteniendolo sencillo


# 1 Presentación

Esta capa contendra la presntación de datos como es Api, Mvc, WPF, WindowsForm, Maui, Consola

# 2 Reglas de negocio

Esta capa contendra todas la reglas de negocios, validaciones, comisiones, ofertas, impuestos

# 3 core

Esta contiene los Dtos, Interfaces para la interacción con la capa de negocio.

# 3 core

Esta contiene las entidades, Interfaces, para la interacción con la base de datos

# 5 Servicios de terceros

Esta capa es donde de se implementa un servicio de un proveedor, como puede ser analisis de imagenes y documentos, generación y porcesamiento de datos, consulta de validación de datos con instituciones, como verificación de datos en el Ine, Validez de Rfc, Curp

# 6 Persistencia

Es la capa que hace el enlace con el registro, modificación y eleiminación de datos, que puede ser una base de datos SQL Nosql, archivo de texto, servicio de persistencia de datos



# Errores

## No permite management studio actulizar una tabla
The "Saving changes is not permitted" error in SQL Server Management Studio (SSMS) occurs when attempting to save modifications to a table that necessitate the table being dropped and re-created. This safety feature is enabled by default in SSMS to prevent accidental data loss, as re-creating a table can lead to the loss of metadata and potentially data if not handled carefully.
To resolve this issue and allow saving of such changes, the following steps can be taken: 

    Open SSMS as an administrator.
    Navigate to Tools > Options.
    In the Options window, select "Designers" from the left-hand menu.
    Uncheck the box labeled "Prevent saving changes that require table re-creation."
    Click "OK" to apply the changes.