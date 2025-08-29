using Microsoft.Win32.SafeHandles;
using System;
using System.ComponentModel.Design;
class SistemaCadastro
{
    static void Main()
    {
        string emailCadastrado;
        string senhaCadastrada;
        bool emailFlag = false;
        bool senhaFlag = false;

        Console.WriteLine("Bem-Vindo ao sistema de cadastro");
        Console.WriteLine("Cadastre seu email:");
        emailCadastrado = Console.ReadLine();
        while (emailFlag == false)
        {
            if (emailCadastrado.Contains("@"))
            {
                emailFlag = true;
                break;
            }
            if (emailFlag == false)
            {
                Console.WriteLine("digite um email valido");
                emailCadastrado = Console.ReadLine();
            }
        }
        Console.Clear();
        Console.WriteLine("Email cadastrado.");
        Console.WriteLine();
        Console.WriteLine("Cadastre sua senha:");
        senhaCadastrada = Console.ReadLine();
        while (senhaFlag == false)
        {
            if (senhaCadastrada.Length >= 8)
            {
                senhaFlag = true;
                break;
            }
            if (senhaFlag == false)
            {
                Console.WriteLine("digite uma senha valida(ex:Senha@1)");
                senhaCadastrada = Console.ReadLine();
            }
        }
        Console.WriteLine("Senha cadastrada.");
        Console.Clear();

        bool acertou = false;
        int tentativas = 3;
        string login = emailCadastrado;
        string senha = senhaCadastrada;
        Console.WriteLine("Digite seu Login e Senha");
        login = Console.ReadLine();
        Console.WriteLine();
        senha = Console.ReadLine();

        while (tentativas > 0)
        {
            bool errou = false;
            if (emailCadastrado != login)
            {
                errou = true;
                Console.WriteLine();
            }
            if (senhaCadastrada != senha)
            {
                errou = true;
                Console.WriteLine();
            }
            if (errou == false)
            {
                acertou = true;
                tentativas = 0;
            }
            if (errou == true)
            {
                tentativas--;
                Console.WriteLine("Senha ou Login incorretos");
                Console.WriteLine("tentaivas  restante: " + tentativas);
                if (tentativas > 0)
                {
                    Console.WriteLine("Digite seu Login e Senha");
                    login = Console.ReadLine();
                    Console.WriteLine();
                    senha = Console.ReadLine();
                }
             }
        }    
        if (acertou == true)
        {
            Console.WriteLine("Login efetuado com sucesso");
        }
        if (acertou == false)
        {
            Console.WriteLine("Bloqueado por excesso de tenativas");
        }
    }     
}
