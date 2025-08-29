using System;
using System.Collections.Generic;


namespace EstacionamentoApp.Models
{
public class Estacionamento
{
private readonly decimal precoInicial;
private readonly decimal precoPorHora;
private readonly HashSet<string> veiculos;


public Estacionamento(decimal precoInicial, decimal precoPorHora)
{
this.precoInicial = precoInicial;
this.precoPorHora = precoPorHora;
veiculos = new HashSet<string>(StringComparer.InvariantCultureIgnoreCase);
}


public void AdicionarVeiculo(string placa)
{
veiculos.Add(placa.Trim().ToUpperInvariant());
}


public bool Contem(string placa)
{
return veiculos.Contains((placa ?? "").Trim());
}


public decimal RemoverVeiculo(string placa, int horas)
{
placa = (placa ?? "").Trim();
if (!veiculos.Contains(placa))
{
return 0m;
}
veiculos.Remove(placa);
return precoInicial + (precoPorHora * horas);
}


public List<string> ListarVeiculos()
{
return new List<string>(veiculos);
}
}
}