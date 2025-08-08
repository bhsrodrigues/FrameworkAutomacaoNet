# language: pt-BR

@Login
Funcionalidade: Login

Cenario: 01 Login sem sucesso (usuario não existente)

	Dado que esteja no site "https://www.saucedemo.com/"
	Quando informo o usuario "xpto" e senha "1234"
	Entao sera exibido erro de usuario e senha invalidos

Cenario: 02 Login sem sucesso (usuario bloqueado)
	Dado que esteja em site "https://www.saucedemo.com/"
	Quando informo o usuario "asdffdsa" e senha "123456"
	Entao sera exibido erro de usuario bloqueado

@LoginComSucesso
Cenario: 03 Login com sucesso
	Dado que esteja em site "https://www.saucedemo.com/"
	Quando informo o usuario "standard_user" e senha "secret_sauce"
	Entao login sera realizado com sucesso