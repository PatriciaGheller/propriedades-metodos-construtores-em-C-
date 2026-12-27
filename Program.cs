using ExemploExplorando.Models;

Pessoa p1 = new Pessoa();
p1.Nome = "Patrícia";
p1.Sobrenome = "Gheller";

Pessoa p2 = new Pessoa();
p2.Nome = "Andressa";
p2.Sobrenome = "Da Silva Gheller";

Curso cursoDeIngles = new Curso();
cursoDeIngles.Nome = "Ingles";
cursoDeIngles.Alunos = new List<Pessoa>();

cursoDeIngles.AdicionarAluno(p1);
cursoDeIngles.AdicionarAluno(p2);
cursoDeIngles.ListarAlunos();
























/*Pessoa p1 = new Pessoa();
p1.Nome = "Patrícia";
p1.Sobrenome = "Gheller";
p1.Idade = 40;
p1.Apresentar();
*/


