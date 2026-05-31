# EventoApp

Aplicativo .NET MAUI para cadastro de eventos com exibição de resumo.

## Funcionalidades

- Cadastro de evento com:
  - Nome do evento
  - Data de início
  - Data de término
  - Número de participantes
  - Local do evento
  - Custo por participante
- Cálculo automático da duração do evento usando `DateTime` e `TimeSpan`.
- Cálculo do custo total com base no número de participantes.
- Navegação para uma nova página de resumo que apresenta todos os dados formatados.

## Estrutura do projeto

- `EventoApp/EventoApp.csproj` - projeto .NET MAUI para Windows.
- `EventoApp/App.xaml` / `App.xaml.cs` - configuração do app e da navegação.
- `EventoApp/MainPage.xaml` / `MainPage.xaml.cs` - formulário de cadastro.
- `EventoApp/ResumoEventoPage.xaml` / `ResumoEventoPage.xaml.cs` - página de resumo do evento.
- `EventoApp/Models/Evento.cs` - modelo com propriedades e lógica de cálculo.

## Como abrir

Abra o diretório `e:\app agenda 15` no Visual Studio 2022 ou 2023 com suporte a .NET MAUI.

## Observações

Este projeto foi criado manualmente para atender aos requisitos de cadastro de eventos e resumo em nova página.
