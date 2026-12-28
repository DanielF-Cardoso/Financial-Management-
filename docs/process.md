# Requisitos e processo

## Requisitos funcionais

1. Cadastrar usuário e autenticar com JWT.
2. Criar, listar, consultar, alterar e excluir gastos e receitas.
3. Filtrar gastos e receitas por período, com paginação.
4. Manter categorias próprias, além das compartilhadas.
5. Definir um orçamento por categoria e mês.
6. Alertar quando um orçamento for excedido.
7. Consultar saldo mensal, total por categoria e orçado contra realizado.
8. Converter um gasto para outra moeda.
9. Permitir que o admin liste usuários e crie categorias compartilhadas.

## Requisitos não funcionais

1. Cada usuário acessa somente os próprios dados.
2. Senhas são armazenadas com hash.
3. Segredos ficam fora do repositório.
4. Toda requisição tem um correlation id nos logs.
5. Falhas do serviço de câmbio não derrubam a API.

## Refinamento técnico

| Decisão | Motivo |
| :--- | :--- |
| EF Core na escrita e Dapper nos relatórios | Regras no domínio e SQL direto na leitura |
| Outbox para eventos | O evento não se perde se a API cair após salvar |
| Cache em memória | Simples e suficiente para uma instância |
| Recurso de outro usuário retorna 404 | Não revela que o registro existe |

## Definition of Ready

1. História escrita com critério de aceite.
2. Regras de negócio e termos definidos.
3. Contrato do endpoint combinado.
4. Dependências identificadas.

## Definition of Done

1. Critérios de aceite atendidos.
2. Build sem avisos.
3. Testes de unidade e integração passando.
4. Endpoint documentado no Swagger.
5. Migration criada quando o modelo mudar.
6. Nenhum segredo no código.
