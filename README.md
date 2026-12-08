# Calculadora sencilla en WPF

Aplicación de escritorio desarrollada en **C#** utilizando **Windows Presentation Foundation (WPF)** y **XAML**. Este proyecto fue construido como reto práctico de programación orientada a objetos y desarrollo de interfaces gráficas en .NET.

No ia slop
## Funcionalidades

- Suma (`+`), resta (`-`), multiplicación (`x`) y división (`/`).
- Validacion de algunos casos bordes como dividir entre 0 (por mejorar)
- Clear: borrar la información ingresada (reset de la calculadora)
- Undo: eliminar el ultimo digito borrado

## Tecnologías y conceptos aprendidos

* **Lenguaje:** C#
* **Framework UI:** WPF (.NET) / XAML
* **Diseño de interfaz:** `Grid` (`RowDefinitions` y `ColumnDefinitions`).
* **Manejo de eventos:** Enrutamiento de múltiples botones hacia controladores unificados (`ButtonClick`, `OperacionAritmetica`) utilizando casting sobre variables objetos.

## Estructura del proyecto

* `MainWindow.xaml`: interfaz grafica
* `MainWindow.xaml.cs`: logica, backend.

## Cómo ejecutarlo

1. Clona este repositorio:
https://github.com/Sanrisfo/calculadora-wpf.git
2. Abre el archivo de solución (.sln) con Visual Studio.

3.Presiona F5 o haz clic en Iniciar para compilar y ejecutar la aplicación.

<img width="381" height="542" alt="image" src="https://github.com/user-attachments/assets/d3d1205f-4698-459a-b3aa-d7893bf2d90f" />
