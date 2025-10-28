# CRUD con SQL Server, API, WPF y c# .Net

Este proyecto es una aplicación desarrollada en **c# .NET**
Nos permite Crear, Listar, Editar y Eliminar, esto lo permite atraves de una pantalla en xaml, todos los datos son guardados en una bd en SQL Server a traves de nuestra API

## Tecnologias utilizadas

- **Backend**: c#, .NET, xaml
- **Base de datos**: SQL Server
- **Librerias**: Microsoft.EntityFrameworkCore.Tools, Newtonsoft.Json, System.Net.Http

## Estructura del proyecto

WebAPIWPF/

- DATA/
  - Context/
    - AppDbContext.cs _#Conexión entre nuestros modelos y nustra base de datos_
  - Migrations/
    - 20240827170348_Second.cs _#Migración de nuestra base de datos_
    - AppDbContextModelSnapshot.cs _#Creación de nuestra tabla_
- Models/
  - Models/
    - Person.cs _#Representa los datos y la lógica_
- WebAPI/
  - Controllers/
    - PersonController.cs _#Creación de nuestros endpoints y su comportamiento_
  - appsettings.json _#Conexión a nuestra base de datos_
  - Program.cs _##Creación de variable para nuestra cadena de conexión y registro de servicio_
- WebAPIWPF/
  - Commands/
    - RelayCommand.cs _#Nuestro puente entre la View y ViewModels_
  - ViewModels/
    - PersonViewModel.cs _#Contiene la lógica específica para manejar los datos de los usuarios_
    - ViewModelBase.cs _#Clase base que implementa la infraestructura para los ViewModels_
  - Views/
    - PersonView.xaml _#Interfaz del usuario_
- README.md _#Instrucciones_

## Instalación y ejecución

1. Deben clonar este repositorio:

- git clone https://github.com/JoseOH28/API-MVVM-SQLSERVER-WPF.git
- cd API-MVVM-SQLSERVER-WPF

2. Habralo en Visual studio e instale el paguete NuGet **Microsoft.EntityFrameworkCore.Tools, Newtonsoft.Json, System.Net.Http** y ejecute la aplicación

## Funcionalidades

- Almacena datos personales como el nombre, edad y la fecha y hora en la que se registro
- Lista las personas para que podamos visualizar los datos guardados, ademas de mostrar la fecha de registro, la convierte a milisigundos y la muestra en milisegundos
- Edita los datos de las personas
- Elimina personas
