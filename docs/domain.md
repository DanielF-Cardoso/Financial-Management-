# Domínio

## Domain Storytelling

1. Mary cria uma conta e faz login.
2. Mary define um orçamento de 100 reais para Food em dezembro.
3. Mary registra um gasto de 150 reais em Food.
4. O sistema percebe que o orçamento foi excedido e cria um alerta.
5. Mary consulta o alerta e compara o orçado com o realizado.

## Linguagem ubíqua

| Termo | Significado |
| :--- | :--- |
| Expense | Gasto de um usuário em uma categoria |
| Income | Receita de um usuário |
| Category | Classificação de gastos, compartilhada ou própria do usuário |
| Budget | Limite de gasto por categoria, ano e mês |
| Budget Alert | Registro de que um orçamento foi excedido |
| Money | Valor com moeda |

## Event Storming

| Comando | Agregado | Evento | Reação |
| :--- | :--- | :--- | :--- |
| Registrar ou alterar gasto | Expense | `ExpenseRecordedEvent` | Avaliar o orçamento do mês |
| Criar orçamento ou alterar limite | Budget | `BudgetLimitDefinedEvent` | Avaliar os gastos do mês |
| Avaliar orçamento | BudgetAlert | nenhum | Criar ou atualizar o alerta |

## Contextos delimitados

| Contexto | Responsabilidade |
| :--- | :--- |
| Identity | Cadastro, login e papéis |
| Transactions | Gastos, receitas e categorias |
| Budgeting | Orçamentos e alertas |
| Reporting | Consultas de leitura |

Os contextos são separações lógicas dentro da mesma aplicação e do mesmo banco. Budgeting reage a Transactions por meio de eventos.

## Consistência eventual

O evento é gravado na tabela `OutboxMessages` na mesma transação do gasto. O `OutboxProcessor` lê a tabela a cada 2 segundos e executa o handler. Cada mensagem tem até 5 tentativas.

O processamento pode se repetir sem duplicar dados, porque existe no máximo um alerta por orçamento. O alerta é um histórico: ele continua registrado mesmo que o gasto seja reduzido depois.

O processador considera uma única instância da API. Com várias instâncias, seria preciso reservar as mensagens antes de processar.
