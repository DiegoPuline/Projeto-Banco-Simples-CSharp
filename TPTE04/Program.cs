using System;
using System.Collections.Generic;
using System.Linq;
using static TPTE04.Registro;

namespace TPTE04
{


    public class Endereco
    {

        public List<Endereco> enderecos = new List<Endereco>();

        public int Id { get; set; }
        public string Logradouro { get; set; }
        public int Numero { get; set; }
        public string Bairro { get; set; }
        public string Cidade { get; set; }
        public string Estado { get; set; }

        public bool atualizaEndereco(string logradouro, int numero, string bairro, string cidade, string estado)
        {
            Logradouro = logradouro;
            Numero = numero;
            Bairro = bairro;
            Cidade = cidade;
            Estado = estado;
            return true;
        }
    }


    public class Cliente
    {

        public List<Cliente> clientes = new List<Cliente>();

        public string Nome;

        public string Email;

        public int Numero;

        public Endereco Endereco;

        public string Telefone;

        public bool atualizaEmail(string email)
        {
            Email = email;
            return true;
        }

        public bool atualizaNumero(int numero)
        {
            Numero = numero;
            return true;
        }

        public bool atualizarEndereco(string logradouro, int numero, string bairro, string cidade, string estado)
        {
            Endereco.Logradouro = logradouro;
            Endereco.Numero = numero;
            Endereco.Bairro = bairro;
            Endereco.Cidade = cidade;
            Endereco.Estado = estado;
            return true;
        }
    }

    public class Conta
    {
        public List<Conta> contas = new List<Conta>();

        public int Id;
        public Cliente Cliente;
        public double Saldo = 0;

        public bool Depositar(double valor, Registro registro)
        {
            Saldo += valor;
            registro.items.Add(new Item { Id = registro.items.Count(), NumeroConta1 = Id.ToString(), NumeroConta2 = null, Valor = valor });
            return true;
        }

        public bool Sacar(double valor, Registro registro)
        {
            Saldo -= valor;
            registro.items.Add(new Item { Id = registro.items.Count(), NumeroConta1 = Id.ToString(), NumeroConta2 = null, Valor = (valor-(2*valor))});
            return true;
        }

        public bool Transferir(double valor, Conta conta, Registro registro)
        {
            conta.Saldo += valor;
            Saldo -= valor;
            registro.items.Add(new Item {Id = registro.items.Count(), NumeroConta1 = Id.ToString(), Valor = valor, NumeroConta2 = conta.Id.ToString()});
            return true;
        }
    }

    public class Registro
    {

        public List<Item> items = new List<Item>();

        public class Item
        {
            public int Id { get; set; }
            public string NumeroConta1 { get; set; }
            public double Valor { get; set; }
            public string NumeroConta2 { get; set; }
        }


    }

    internal class Program
    {

        static int LerInteiro(string mensagem)
        {
            while (true)
            {
                Console.WriteLine(mensagem);
                if (int.TryParse(Console.ReadLine(), out int resultado))
                    return resultado;
                
                Console.Clear();
                Console.WriteLine("Favor inserir um número válido.");
                Console.ReadKey();
                Console.Clear();
            }
        }

        static string LerTelefone(string mensagem)
        {
            while (true)
            {
                Console.WriteLine(mensagem);
                string num = Console.ReadLine();
                if (num.All(char.IsDigit))
                    if(num.Length == 11)
                    {
                        num = "55" + num;
                        return $"+{num.Substring(0, 2)}({num.Substring(2,2)}){num.Substring(4, 5)}-{num.Substring(9)}";
                    } else if (num.Length == 13)
                    {
                        return $"+{num.Substring(0, 2)}({num.Substring(2,2)}){num.Substring(4, 4)}-{num.Substring(8)}";
                    }
                
                Console.Clear();
                Console.WriteLine("Favor inserir um número válido.");
                Console.ReadKey();
                Console.Clear();
            }
        }

        static string LerCampoObrigatorio(string mensagem)
        {
            while (true)
            {
                Console.WriteLine(mensagem);
                string temp = Console.ReadLine();
                if (temp != "")
                    return temp;
                
                Console.Clear();
                Console.WriteLine("Campo obrigatório.");
                Console.ReadKey();
                Console.Clear();
            }
        }

        static string LerCampoNaoObrigatorio(string mensagem)
        {
            while (true)
            {
                Console.WriteLine(mensagem);
                string temp = Console.ReadLine();
                if (temp != "")
                    return temp;
                
                return "Nao informado";
            }
        }
        static void Main(string[] args)
        {
            Registro registro = new Registro();
            Cliente cliente = new Cliente();
            Conta conta = new Conta();

            //---------------------------
            //Menu
            int o = 0;
            int i = 0;
            int j = 0;
            int k = 0;
            int l = 0;
            //---------------------------
            //Cliente
            string nome;
            string email;
            string telefone;
            //---------------------------
            //Endereço
            string logradouro;
            string bairro;
            int numero;
            string cidade;
            string estado;
            //---------------------------
            //Conta
            int ID = 0;
            int ID2 = 0;
            double saldo;
            //---------------------------


            while(o != 4)
            {
                Console.Clear();
                Console.WriteLine("Insira a area que deseja acessar:");
                Console.WriteLine("1 - Clientes");
                Console.WriteLine("2 - Contas");
                Console.WriteLine("3 - Registros");
                Console.WriteLine("4 - Fim\n");

                try
                {
                    o = int.Parse(Console.ReadLine());

                    //1- AREA DO CLIENTE-----------------------------------------------------------------------------------------------------
                    if(o == 1)
                    {
                        while(o != 4)
                        {
                            Console.Clear();
                            Console.WriteLine("Insira a funcao desejada:");
                            Console.WriteLine("1 - Cadastrar cliente");
                            Console.WriteLine("2 - Atualizar cliente");
                            Console.WriteLine("3 - Dados cliente");
                            Console.WriteLine("4 - Retorna\n");
                            try
                            {
                                //1 - CADASTRO DE CLIENTE
                                o = int.Parse(Console.ReadLine());
                                if (o == 1)
                                {
                                    Console.Clear();
                                    nome = LerCampoObrigatorio("Insira o nome do cliente:");

                                    email = LerCampoNaoObrigatorio("Insira o email do cliente:");

                                    telefone = LerTelefone("Insira o telefone do cliente:");

                                    logradouro = LerCampoObrigatorio("Insira o logradouro do cliente:");

                                    bairro = LerCampoObrigatorio("Insira o bairro do cliente:");

                                    numero = LerInteiro("Insira o número do endereço do cliente:");

                                    cidade = LerCampoObrigatorio("Insira a cidade do cliente:");

                                    estado = LerCampoObrigatorio("Insira a estado do cliente:");

                                    Endereco endereco = new Endereco();
                                    endereco.enderecos.Add(new Endereco { Id = endereco.enderecos.Count(), Logradouro = logradouro, Bairro = bairro, Cidade = cidade, Estado = estado, Numero = numero }); ;

                                    new Cliente();
                                    cliente.clientes.Add(new Cliente { Nome = nome, Email = email, Telefone = telefone, Endereco = endereco.enderecos[endereco.enderecos.Count()-1] });

                                    Console.Clear();
                                    Console.WriteLine("Cliente adicionado com sucesso!");
                                    Console.ReadLine();
                                }


                                //2 - ATUALIZAR CLIENTE
                                else if (o == 2)
                                {
                                    Console.Clear();
                                    Console.WriteLine("Nome do cliente que deseja atualizar:");
                                    nome = Console.ReadLine();

                                    for (i = 0; i < cliente.clientes.Count(); i++)
                                    {

                                        if (cliente.clientes[i].Nome == nome)
                                        {
                                            ID = i;
                                            Console.Clear();
                                            Console.WriteLine("Cliente encontrado!\n");

                                            while (o != 4)
                                            {
                                                Console.WriteLine($"Selecionado: " + cliente.clientes[ID].Nome + "\n");
                                                Console.WriteLine("1 - Atualizar email");
                                                Console.WriteLine("2 - Atualizar numero");
                                                Console.WriteLine("3 - Atualizar endereço");
                                                Console.WriteLine("4 - Retorna\n");

                                                try
                                                {
                                                    o = int.Parse(Console.ReadLine());

                                                    if (o == 1)
                                                    {
                                                        Console.Clear();
                                                        Console.WriteLine("Insira o novo email:");
                                                        cliente.clientes[ID].atualizaEmail(Console.ReadLine());

                                                    }
                                                    else if (o == 2)
                                                    {
                                                        Console.Clear();
                                                        Console.WriteLine("Insira o novo numero:");
                                                        cliente.clientes[ID].atualizaNumero(int.Parse(Console.ReadLine()));

                                                    }
                                                    else if(o == 3)
                                                    {
                                                        Console.Clear();
                                                        Console.WriteLine("Insira o novo logradouro:");
                                                        logradouro = Console.ReadLine();
                                                        Console.WriteLine("Insira o novo bairro: ");
                                                        bairro = Console.ReadLine();
                                                        Console.WriteLine("Insira o novo numero:");
                                                        numero = int.Parse(Console.ReadLine());
                                                        Console.WriteLine("Insira a nova cidade");
                                                        cidade = Console.ReadLine();
                                                        Console.WriteLine("Insira o novo estado");
                                                        estado = Console.ReadLine();

                                                        cliente.clientes[ID].atualizarEndereco(logradouro, numero, bairro, cidade, estado);

                                                    }
                                                    else if(o == 4)
                                                    {
                                                        o = 0;
                                                        break;
                                                    }

                                                }
                                                catch (FormatException)
                                                {
                                                    Console.Clear();
                                                    Console.WriteLine("Favor inserir um número");
                                                    Console.ReadKey();
                                                    Console.Clear();
                                                    continue;
                                                }

                                                Console.Clear();
                                            }

                                        }
                                        else
                                        {
                                            j++;
                                        }

                                    }

                                    if (j == cliente.clientes.Count())
                                    {
                                        Console.Clear();
                                        Console.WriteLine("Cliente não encontrado");
                                        Console.ReadKey();
                                    }

                                    i = 0; j = 0;

                                }


                                //3- DADOS DO CLIENTE
                                else if (o == 3)
                                {
                                    Console.Clear();
                                    Console.WriteLine("Nome do cliente que deseja buscar:");
                                    nome = Console.ReadLine();

                                    for (i = 0; i < cliente.clientes.Count(); i++)
                                    {

                                        if (cliente.clientes[i].Nome == nome)
                                        {
                                            ID = i;
                                            Console.Clear();
                                            Console.WriteLine("Cliente encontrado!\n");

                                            Console.WriteLine($"Nome: " + cliente.clientes[ID].Nome);
                                            Console.WriteLine($"Email: " + cliente.clientes[ID].Email);
                                            Console.WriteLine($"Telefone: " + cliente.clientes[ID].Telefone);
                                            Console.WriteLine($"Endereço: " + cliente.clientes[ID].Endereco.Logradouro + " " + cliente.clientes[ID].Endereco.Numero + ", " + cliente.clientes[ID].Endereco.Bairro + " - " + cliente.clientes[ID].Endereco.Cidade + ", " + cliente.clientes[ID].Endereco.Estado);
                                            Console.ReadKey();

                                        }
                                    }
                                    i = 0; j = 0;
                                }


                                //4- RETORNO
                                else if(o == 4)
                                {
                                    o = 0;
                                    break;
                                }
                            } catch (FormatException)
                            {
                                Console.Clear();
                                Console.WriteLine("Favor inserir um número");
                                Console.ReadKey();
                                Console.Clear();
                                continue;
                            }
                        }
                    }


                    //2- AREA DE CONTAS ------------------------------------------------------------------------------------------------
                    else if (o == 2)
                    {
                        while (o != 6)
                        {
                            Console.Clear();
                            Console.WriteLine("Insira a funcao desejada");
                            Console.WriteLine("1 - Abrir uma conta");
                            Console.WriteLine("2 - Fechar uma conta");
                            Console.WriteLine("3 - Fazer um depósito");
                            Console.WriteLine("4 - Fazer um saque");
                            Console.WriteLine("5 - Fazer uma transferência");
                            Console.WriteLine("6 - Retorno");
 
                            try
                            {

                                o = int.Parse(Console.ReadLine());


                                //1 - ABRIR UMA CONTA
                                if (o == 1)
                                {
                                    Console.Clear();
                                    Console.WriteLine("Insira o nome do cliente: ");
                                    nome = Console.ReadLine();

                                    for (i = 0; i < cliente.clientes.Count(); i++)
                                    {

                                        if (cliente.clientes[i].Nome == nome)
                                        {
                                            ID = i;
                                            if (conta.contas.Count() <= ID)
                                            {
                                                Console.Clear();
                                                conta.contas.Add(new Conta { Id = (conta.contas.Count()), Cliente = cliente.clientes[ID], Saldo = 0 });
                                                Console.WriteLine("Conta criada.");
                                                Console.ReadKey();
                                            }
                                            else if (conta.contas[ID].Cliente == cliente.clientes[ID])
                                            {
                                                Console.Clear();
                                                Console.WriteLine("Conta já existente");
                                                Console.ReadKey();
                                            }
                                            else
                                            {
                                                Console.Clear();
                                                conta.contas.Add(new Conta { Id = (conta.contas.Count()), Cliente = cliente.clientes[ID], Saldo = 0 });
                                                Console.WriteLine("Conta criada.");
                                                Console.ReadKey();
                                            }

                                        }
                                        else
                                        {
                                            j++;
                                        }

                                    }
                                    i = 0; j = 0;

                                    if (j == cliente.clientes.Count())
                                    {
                                        Console.Clear();
                                        Console.WriteLine("Cliente não encontrado");
                                        Console.ReadKey();
                                    }
                                }


                                //2 - FECHAR UMA CONTA
                                else if (o == 2)
                                {
                                    Console.Clear();
                                    Console.WriteLine("Insira o nome do cliente: ");

                                    nome = Console.ReadLine();

                                    for (i = 0; i < cliente.clientes.Count(); i++)
                                    {

                                        if (cliente.clientes[i].Nome == nome)
                                        {
                                            ID = i;

                                            if (conta.contas[ID].Cliente == cliente.clientes[ID])
                                            {
                                                if (conta.contas[ID].Saldo < 0)
                                                {
                                                    Console.Clear();
                                                    Console.WriteLine("Conta com dívidas em aberto.");
                                                    Console.ReadKey();
                                                }
                                                else
                                                {
                                                    Console.Clear();
                                                    conta.contas.Remove(conta.contas[ID]);
                                                    Console.WriteLine("Conta Removida.");
                                                    Console.ReadKey();
                                                }
                                            }
                                            else
                                            {
                                                Console.Clear();
                                                Console.WriteLine("O Cliente não possui conta.");
                                                Console.ReadKey();
                                            }

                                        }
                                        else
                                        {
                                            j++;
                                        }

                                    }
                                    i = 0; j = 0;

                                    if (j == cliente.clientes.Count())
                                    {
                                        Console.Clear();
                                        Console.WriteLine("Cliente não encontrado");
                                        Console.ReadKey();
                                    }

                                }


                                //3 - FAZER DEPOSITO
                                else if (o == 3)
                                {
                                    Console.Clear();
                                    Console.WriteLine("Nome da conta: ");
                                    nome = Console.ReadLine();

                                    for (i = 0; i < cliente.clientes.Count(); i++)
                                    {

                                        if (cliente.clientes[i].Nome == nome)
                                        {
                                            ID = i;

                                            for (k = 0; k < cliente.clientes.Count(); k++)
                                            {
                                                if (conta.contas[k].Cliente == cliente.clientes[ID])
                                                {
                                                    Console.Clear();
                                                    Console.WriteLine($"Saldo atual: " + conta.contas[ID].Saldo);
                                                    Console.WriteLine("Insira o valor para depósito: ");
                                                    try
                                                    {
                                                        
                                                        conta.contas[k].Depositar(double.Parse(Console.ReadLine()), registro);
                                                        Console.Clear();
                                                        Console.WriteLine("Depósito realizado com sucesso");
                                                        Console.ReadKey();

                                                    }
                                                    catch (FormatException)
                                                    {
                                                        Console.WriteLine("Insira um valor válido.");
                                                        Console.ReadKey();
                                                    }
                                                    break;
                                                } else
                                                {
                                                    l++;
                                                }
                                                
                                            }
                                            if (l == cliente.clientes.Count())
                                            {
                                                Console.WriteLine("Cliente não possui uma conta");
                                            }

                                        }
                                        else
                                        {
                                            j++;
                                        }

                                    }
                                    i = 0; j = 0; k = 0;

                                    if (j == cliente.clientes.Count())
                                    {
                                        Console.Clear();
                                        Console.WriteLine("Cliente não encontrado");
                                        Console.ReadKey();
                                    }
                                }


                                //4 - FAZER SAQUE
                                else if (o == 4)
                                {
                                    Console.Clear();
                                    Console.WriteLine("Nome da conta: ");
                                    nome = Console.ReadLine();

                                    for (i = 0; i < cliente.clientes.Count(); i++)
                                    {

                                        if (cliente.clientes[i].Nome == nome)
                                        {
                                            ID = i;

                                            if (conta.contas[ID].Cliente == cliente.clientes[ID])
                                            {
                                                Console.Clear();
                                                Console.WriteLine($"Saldo atual: " + conta.contas[ID].Saldo);
                                                Console.WriteLine("Insira o valor para saque: ");
                                                try
                                                {
                                                    saldo = double.Parse(Console.ReadLine());

                                                    if (saldo < conta.contas[ID].Saldo)
                                                    {
                                                        Console.Clear();
                                                        conta.contas[ID].Sacar(saldo, registro);

                                                        Console.WriteLine("Saque realizado com sucesso.");
                                                        Console.ReadKey();
                                                    }
                                                    else
                                                    {
                                                        Console.Clear();
                                                        Console.WriteLine("Saldo insuficiente.");
                                                    }
                                                }
                                                catch (FormatException)
                                                {
                                                    Console.Clear();
                                                    Console.WriteLine("Insira um valor válido.");
                                                }
                                                Console.ReadKey();
                                            }
                                            else
                                            {
                                                Console.Clear();
                                                conta.contas.Add(new Conta { Id = conta.contas.Count(), Cliente = cliente.clientes[ID], Saldo = 0 });
                                                Console.WriteLine("Cliente não possui uma conta.");
                                                Console.ReadKey();
                                            }

                                        }
                                        else
                                        {
                                            j++;
                                        }

                                    }
                                    i = 0; j = 0;

                                    if (j == cliente.clientes.Count())
                                    {
                                        Console.Clear();
                                        Console.WriteLine("Cliente não encontrado");
                                        Console.ReadKey();
                                    }
                                }


                                //5 - FAZER TRANSFERENCIA
                                else if (o == 5)
                                {
                                    Console.Clear();
                                    Console.WriteLine("Insira a conta a ser retirado o valor: ");
                                    nome = Console.ReadLine();

                                    for (i = 0; i < cliente.clientes.Count(); i++)
                                    {

                                        if (cliente.clientes[i].Nome == nome && k == 0)
                                        {
                                            ID = i;

                                            if (conta.contas[ID].Cliente == cliente.clientes[ID])
                                            {
                                                Console.Clear();
                                                Console.WriteLine("Insira a conta destinatária: ");
                                                nome = Console.ReadLine();

                                                for (k = 0; k < cliente.clientes.Count(); k++)
                                                {

                                                    if (cliente.clientes[k].Nome == nome)
                                                    {
                                                        ID2 = k;

                                                        if (conta.contas[ID2].Cliente == cliente.clientes[ID2])
                                                        {
                                                            Console.Clear();
                                                            Console.WriteLine($"Saldo atual: " + conta.contas[ID].Saldo);
                                                            Console.WriteLine("Insira o valor a ser transferido: ");
                                                            try
                                                            {
                                                                saldo = double.Parse(Console.ReadLine());

                                                                if (saldo < 0)
                                                                {
                                                                    Console.Clear();
                                                                    Console.WriteLine("Valor inválido");
                                                                    Console.ReadKey();
                                                                }
                                                                else if (saldo > conta.contas[ID].Saldo)
                                                                {
                                                                    Console.Clear();
                                                                    Console.WriteLine("Saldo insuficiente");
                                                                    Console.ReadKey();
                                                                }
                                                                else
                                                                {
                                                                    conta.contas[ID].Saldo -= saldo;
                                                                    conta.contas[ID2].Saldo += saldo;
                                                                    registro.items.Add(new Item { Id = registro.items.Count(), NumeroConta1 = ID.ToString(), NumeroConta2 = ID2.ToString(), Valor = saldo });
                                                                    Console.Clear();
                                                                    Console.WriteLine("Transferência bem-sucedida.");
                                                                    Console.ReadKey();
                                                                    break;
                                                                }
                                                            }
                                                            catch (FormatException)
                                                            {
                                                                Console.WriteLine("Valor inválido");
                                                            }
                                                        }
                                                        else
                                                        {
                                                            Console.Clear();
                                                            Console.WriteLine("Destinatário não possui uma conta.");
                                                            Console.ReadKey();
                                                        }

                                                    }
                                                    else
                                                    {
                                                        j++;
                                                    }

                                                }

                                                if (j == cliente.clientes.Count())
                                                {
                                                    Console.Clear();
                                                    Console.WriteLine("Destinatário não encontrado");
                                                    Console.ReadKey();
                                                }
                                            }
                                            else
                                            {
                                                Console.Clear();
                                                Console.WriteLine("Cliente não possui uma conta.");
                                                Console.ReadKey();
                                            }

                                        }
                                        else if(k != 0)
                                        {
                                            break;
                                        } else
                                        {
                                            j++;
                                        }

                                    }
                                    i = 0; j = 0;

                                    if (j == cliente.clientes.Count())
                                    {
                                        Console.Clear();
                                        Console.WriteLine("Cliente não encontrado");
                                        Console.ReadKey();
                                    }
                                }


                            }
                            catch (FormatException)
                            {
                                Console.Clear();
                                Console.WriteLine("Favor inserir um número");
                                Console.ReadKey();
                                Console.Clear();
                                continue;
                            }
                        }
                    }


                    //3 - REGISTROS
                    else if(o == 3)
                    {
                        int numeroConta1;
                        int numeroConta2;

                        Console.Clear();

                        for(i = 0; i < registro.items.Count; i++)
                        {
                            numeroConta1 = int.Parse(registro.items[i].NumeroConta1);

                            if (registro.items[i].NumeroConta2 == null)
                            {
                                if (registro.items[i].Valor < 0)
                                {
                                    double res;

                                    res = registro.items[i].Valor - (registro.items[i].Valor * 2);

                                    Console.WriteLine($"" + i + ": Saque de R$" + res + " por " + conta.contas[numeroConta1].Cliente.Nome);
                                } else
                                {
                                    Console.WriteLine($"" + i + ": Depósito de R$" + registro.items[i].Valor + " por " + conta.contas[numeroConta1].Cliente.Nome);
                                }
                            } else
                            {
                                numeroConta2 = int.Parse(registro.items[i].NumeroConta2);

                                Console.WriteLine($"" + i + ": Transferência de R$" + registro.items[i].Valor + " de " + conta.contas[numeroConta1].Cliente.Nome + " para " + conta.contas[numeroConta2].Cliente.Nome);
                            }
                        }

                        Console.ReadKey();
                    }


                } catch (FormatException)
                {
                    Console.Clear();
                    Console.WriteLine("Favor inserir um número");
                    Console.ReadKey();
                    Console.Clear();
                    continue;
                }

                
            }

        }
    }
}
