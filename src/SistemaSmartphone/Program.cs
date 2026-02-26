// See https://aka.ms/new-console-template for more information
using SistemaSmartphone.Models;

// TODO: Realizar os testes com as classes Nokia e Iphone
Nokia celular1 = new("+55 11 00000-0000", "Nokia Tijolão", "000", 1);
Iphone celular2 = new("+55 11 10000-0000", "Iphone 18 Pro Max", "001", 12);

celular1.Ligar();
celular1.ReceberLigacao();
celular1.InstalarAplicativo("JTube");

celular2.Ligar();
celular2.ReceberLigacao();
celular2.InstalarAplicativo("CapCut");
