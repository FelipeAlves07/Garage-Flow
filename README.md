# GarageFlow — Gestão Inteligente para Oficinas

**Sua oficina em movimento.**

Sistema demonstrativo premium para oficinas mecânicas, centros automotivos e serviços automotivos. Criado como projeto de portfólio para a Luma Labs.

## 🛠️ Stack

- **C#** / **.NET 10**
- **ASP.NET Core**
- **Blazor Web App** (Server Interactivity)
- **Razor Components**
- **CSS Moderno** (custom properties, grid, flexbox)
- **JavaScript** apenas quando necessário

## 📋 Pré-requisitos

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- VS Code ou Visual Studio

## 🚀 Como Executar

```bash
# Restaurar dependências
dotnet restore

# Executar a aplicação
dotnet run
```

A aplicação estará disponível em: `https://localhost:5001` ou `http://localhost:5000`

## 📁 Arquitetura

```
GarageFlow/
├── Components/
│   ├── Layout/          # Layout principal (Rail + TopBar)
│   ├── Pages/           # Páginas da aplicação
│   └── Shared/          # Componentes compartilhados
├── Models/              # Modelos de domínio (C#)
├── Enums/               # Enumerações do sistema
├── Services/            # Serviços de lógica de negócio
├── Data/                # Dados mock
└── wwwroot/             # Assets estáticos (CSS, imagens)
```

## 🏗️ Funcionalidades

### Páginas Hero (Screenshots do Portfólio)
- **Pátio da Oficina** — Visão geral dos veículos com cards de status
- **Mapa dos Boxes** — Representação visual dos boxes de trabalho
- **Ordem de Serviço** — Timeline, serviços, aprovação, pagamento
- **Inspeção Visual** — Diagrama interativo do veículo com checklist
- **Perfil do Veículo** — Histórico completo de serviços

### Funcionalidades Operacionais
- Fluxo Kanban (Entrada → Diagnóstico → Aprovação → Serviço → Finalização → Entrega)
- Nova entrada de veículo (wizard 5 etapas)
- Aprovação/reprovação de orçamentos
- Registro de pagamentos
- Busca global por placa, cliente, OS
- Diretório de clientes com garagem
- Catálogo de serviços
- Gestão de estoque com alertas
- Agenda de capacidade operacional
- Equipe com indicadores de ocupação
- Financeiro com composição de receita

### Dados Fictícios
- 8 veículos brasileiros (Toyota, Honda, VW, Jeep, Chevrolet, Hyundai, Fiat)
- 6 clientes com nomes fictícios
- 5 ordens de serviço em diferentes estágios
- 5 funcionários da oficina
- 8 itens de estoque
- 5 agendamentos

## 🎨 Identidade Visual

**AUTOMOTIVE INDUSTRIAL PREMIUM**

- **Paleta:** Grafite + off-white + âmbar industrial (#e8720c)
- **Tipografia:** Inter (sans-serif) + JetBrains Mono (monospace)
- **Estilo:** Rail lateral compacto + TopBar + cards operacionais
- **Inspiração:** Controle, precisão, velocidade, profissionalismo

## 📱 Responsividade

- **Desktop:** 1920x1080 / 1366x768
- **Tablet:** 768px
- **Mobile:** 390px

## 📸 Telas para Screenshot do Portfólio

1. **Pátio da Oficina** — Grid Kanban com cards de veículos
2. **Mapa dos Boxes** — Visualização dos boxes com veículos
3. **Ordem de Serviço** — Detalhe completo com timeline
4. **Inspeção Visual** — Diagrama interativo do carro
5. **Perfil do Veículo** — Histórico e dados do veículo

## ⚠️ Aviso

Este é um **projeto demonstrativo** criado para portfólio da Luma Labs. Os dados são fictícios e simulados. Não há persistência real, autenticação ou integrações externas.

## 🏢 Luma Labs

Desenvolvido como demonstração de capacidade técnica em C# / .NET / Blazor para desenvolvimento de software empresarial.
