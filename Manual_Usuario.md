# Manual do Usuário - EstoqueFácil

## 1) Como abrir o sistema
1. Abra o terminal na pasta do projeto.
2. Execute `dotnet run`.
3. Aguarde a tela de login.

## 2) Como fazer login
- Usuário: `admin`
- Senha: `admin`
- Clique em **Entrar**.

## 3) Como cadastrar produtos
1. No menu principal, clique em **Produtos**.
2. Preencha Nome, Categoria, Preço e Quantidade.
3. Clique em **Salvar**.
4. Para editar, selecione um item da lista, altere e salve.
5. Para excluir, selecione um item e clique em **Excluir**.
6. Para pesquisar, digite no campo de pesquisa e clique em **Pesquisar**.

## 4) Como cadastrar clientes
1. No menu principal, clique em **Clientes**.
2. Preencha Nome, Telefone e Email.
3. Clique em **Salvar**.
4. Para editar/excluir, selecione o cliente na grade.
5. Use a pesquisa por nome quando necessário.

## 5) Como registrar vendas
1. No menu principal, clique em **Vendas**.
2. Selecione o cliente.
3. Selecione um produto.
4. Verifique preço e estoque exibidos na tela.
5. Digite a quantidade e clique em **Adicionar Item**.
6. Repita para mais itens.
7. Clique em **Finalizar Venda** para gravar no banco.

## 6) Como consultar relatórios
1. No menu principal, clique em **Relatórios**.
2. Veja produtos com estoque baixo (<= 5).
3. Veja todas as vendas registradas.
4. Veja o total geral vendido.

## 7) Problemas comuns
- **Login inválido**: confira usuário e senha (`admin`/`admin`).
- **Erro ao salvar produto**: verifique nome, categoria, preço > 0 e quantidade >= 0.
- **Erro ao salvar cliente**: verifique nome, telefone e email válido (se informado).
- **Venda bloqueada**: quantidade solicitada maior que estoque disponível.
- **Banco não aparece**: execute o sistema ao menos uma vez; o `estoque.db` é criado automaticamente.
