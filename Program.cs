using System;
class HelloWorld
{
	static void Main()
	{
		int Width = 10, Height = 10;

		int Horizontal = 1;
		int Vertical = 1;
		int Altın = 100;
		int PokeTopuFiyati = 20;
		int İksirFiyati = 50;
		int PokemonCani = 100;
		int PoketopuSayisi = 5;
		int IksirSayisi = 2;
		string takim1 = "";
		string takim2 = "";
		string takim3 = "";
		string takim4 = "";
		string takim5 = "";
		string takim6 = "";
		int can1 = 100;
		int can2 = 100;
		int can3 = 100;
		int can4 = 100;
		int can5 = 100;
		int can6 = 100;
		int aktifNo = 1;
		const int MerkezX = 5;
		const int MerkezY = 5;
		const int MarketX = 8;
		const int MarketY = 2;
		Random zar = new Random();



		bool OyunBaşladı = false;

		Console.WriteLine("Profesör Oak: Pokemon dünyasına hoş geldiniz, adınızı giriniz:");
		string OyuncuAdi = Console.ReadLine();
		Console.WriteLine($"{OyuncuAdi}, Bugün Vermilion Şehri'nden ayrılıp Pokemon eğitmeni olma yolculuğuna başlıyorsun. Sana 100 Altın veriyorum, bu altın ile Poketopları ve İksirler alabilirsin. İyi şanslar!");
		Console.WriteLine($"Profesör Oak: Hoş geldin {OyuncuAdi}, Hangi Pokemon ile başlamak istersin?:");

		string PokemonSeçimi = "";
		Console.WriteLine("1. Charmander");
		Console.WriteLine("2. Squirtle");
		Console.WriteLine("3. Bulbasaur");
		Console.WriteLine("4. Pikachu");
		string secim = Console.ReadLine();

		switch (secim)
		{
			case "1":
				PokemonSeçimi = "Charmander";

				break;
			case "2":
				PokemonSeçimi = "Squirtle";
				break;
			case "3":
				PokemonSeçimi = "Bulbasaur";
				break;
			case "4":
				PokemonSeçimi = "Pikachu";
				break;
			default:
				Console.WriteLine("Geçersiz seçim! Profesör Oak senin için Pikachu'yu seçti. ");
				PokemonSeçimi = "Pikachu";
				break;
		}
		Console.WriteLine($"seni seçtim! {PokemonSeçimi}");
		takim1 = PokemonSeçimi;
		OyunBaşladı = true;
		while (OyunBaşladı == true)
		{
			int W = Width + 2, H = Height + 2;

			for (int y = 0; y < H; y++)
			{
				for (int x = 0; x < W; x++)
				{

					if (y == 0 || y == H - 1 || x == 0 || x == W - 1)
						Console.Write("# ");

					else if (x == Horizontal && y == Vertical)
						Console.Write("@ ");
					else if (x == MerkezX && y == MerkezY)
						Console.Write("H ");
					else if (x == MarketX && y == MarketY)
						Console.Write("M ");

					else
						Console.Write(". ");
				}
				Console.WriteLine();
			}
			ConsoleKey key = Console.ReadKey(true).Key;

			int NewHorizontal = Horizontal;
			int NewVertical = Vertical;

			if (key == ConsoleKey.W) NewVertical--;
			else if (key == ConsoleKey.S) NewVertical++;
			else if (key == ConsoleKey.A) NewHorizontal--;
			else if (key == ConsoleKey.D) NewHorizontal++;

			if (NewHorizontal > 0 && NewHorizontal < W - 1 && NewVertical > 0 && NewVertical < H - 1)
			{
				Horizontal = NewHorizontal;
				Vertical = NewVertical;
				Console.WriteLine();
			}
			if (Horizontal == MerkezX && Vertical == MerkezY)
			{
				PokemonCani = 100;
				can1 = 100;
				can2 = 100;
				can3 = 100;
				can4 = 100;
				can5 = 100;
				can6 = 100;
				Console.WriteLine("Pokémon Merkezi: Bütün Pokémon'ların tamamen iyileşti!");
			}
			if (Horizontal == MarketX && Vertical == MarketY)
			{
				Console.WriteLine($"Market'e hoş geldin! Altının: {Altın}");
				Console.WriteLine($"1- İksir ({İksirFiyati} altın)  2- Pokétopu ({PokeTopuFiyati} altın)  3- Çıkış");
				ConsoleKey marketSecimi = Console.ReadKey(true).Key;

				if (marketSecimi == ConsoleKey.D1)
				{
					if (Altın >= İksirFiyati)
					{
						Altın -= İksirFiyati;
						IksirSayisi++;
						Console.WriteLine($"İksir aldın! İksir: {IksirSayisi} | Kalan altın: {Altın}");
					}
					else
					{
						Console.WriteLine("Yeterli altının yok!");
					}
				}
				else if (marketSecimi == ConsoleKey.D2)
				{
					if (Altın >= PokeTopuFiyati)
					{
						Altın -= PokeTopuFiyati;
						PoketopuSayisi++;
						Console.WriteLine($"Pokétopu aldın! Pokétopu: {PoketopuSayisi} | Kalan altın: {Altın}");
					}
					else
					{
						Console.WriteLine("Yeterli altının yok!");
					}
				}
			}
			int sans = zar.Next(1, 101);
			bool binada = (Horizontal == MerkezX && Vertical == MerkezY) || (Horizontal == MarketX && Vertical == MarketY);
			if (sans <= 20 && !binada)
			{
				string vahsiPokemon = zar.Next(1, 21) switch
				{
					1 => "Rattata",
					2 => "Pidgey",
					3 => "Zubat",
					4 => "Caterpie",
					5 => "Weedle",
					6 => "Spearow",
					7 => "Ekans",
					8 => "Sandshrew",
					9 => "Nidoran♀",
					10 => "Nidoran♂",
					11 => "Jigglypuff",
					12 => "Geodude",
					13 => "Anca",
					14 => "Magnemite",
					15 => "AlbayCan",
					16 => "Ponyta",
					17 => "Lapras",
					18 => "Deo",
					19 => "Pirolit",
					20 => "Deuxcharen"
				};
				Console.WriteLine($"Vahşi bir {vahsiPokemon} çıktı!");
				Console.WriteLine("Hangi Pokémon'u göndermek istersin?");
				Console.WriteLine($"1- {takim1} ({can1} HP)");
				if (takim2 != "")
				{
					Console.WriteLine($"2- {takim2} ({can2} HP)");
				}
				if (takim3 != "")
				{
					Console.WriteLine($"3- {takim3} ({can3} HP)");
				}
				if (takim4 != "")
				{
					Console.WriteLine($"4- {takim4} ({can4} HP)");
				}
				if (takim5 != "")
				{
					Console.WriteLine($"5- {takim5} ({can5} HP)");
				}
				if (takim6 != "")
				{
					Console.WriteLine($"6- {takim6} ({can6} HP)");
				}
				ConsoleKey takimSecimi = Console.ReadKey(true).Key;

				aktifNo = 1;
				if (takimSecimi == ConsoleKey.D2 && takim2 != "")
				{
					aktifNo = 2;
				}
				else if (takimSecimi == ConsoleKey.D3 && takim3 != "")
				{
					aktifNo = 3;
				}
				else if (takimSecimi == ConsoleKey.D4 && takim4 != "")
				{
					aktifNo = 4;
				}
				else if (takimSecimi == ConsoleKey.D5 && takim5 != "")
				{
					aktifNo = 5;
				}
				else if (takimSecimi == ConsoleKey.D6 && takim6 != "")
				{
					aktifNo = 6;
				}

				switch (aktifNo)
				{
					case 1:
						PokemonSeçimi = takim1;
						PokemonCani = can1;
						break;
					case 2:
						PokemonSeçimi = takim2;
						PokemonCani = can2;
						break;
					case 3:
						PokemonSeçimi = takim3;
						PokemonCani = can3;
						break;
					case 4:
						PokemonSeçimi = takim4;
						PokemonCani = can4;
						break;
					case 5:
						PokemonSeçimi = takim5;
						PokemonCani = can5;
						break;
					case 6:
						PokemonSeçimi = takim6;
						PokemonCani = can6;
						break;
				}
				int vahsiPokemonCani = 100;
				bool savaşta = true;
				if (PokemonCani <= 0)
				{
					Console.WriteLine($"{PokemonSeçimi} bayılmış, savaşamaz! Önce Pokémon Merkezi'ne git.");
					savaşta = false;
				}
				else
				{
					Console.WriteLine($"Haydi {PokemonSeçimi}, savaş!");
				}
				while (savaşta)
				{
					Console.WriteLine($"{PokemonSeçimi}: {PokemonCani} HP | {vahsiPokemon}: {vahsiPokemonCani} HP");



					Console.WriteLine("1- Saldır");
					Console.WriteLine("2- Çanta");
					Console.WriteLine("3- Kaç");
					ConsoleKey seçenek = Console.ReadKey(true).Key;

					switch (seçenek)
					{
						case ConsoleKey.D1:
							Console.WriteLine($"{PokemonSeçimi} saldırdı!");
							int hasar = zar.Next(1, 21);


							if (hasar >= 19)
							{
								vahsiPokemonCani -= 35;
								Console.WriteLine("KRİTİK VURUŞ!");
							}
							else
							{
								vahsiPokemonCani -= hasar;
							}

							if (vahsiPokemonCani <= 0)
							{
								Console.WriteLine($"Vahşi {vahsiPokemon} yenildi!");
								int kazanilanAltın = zar.Next(10, 31);
								Altın += kazanilanAltın;
								Console.WriteLine($"{kazanilanAltın} altın kazandın! Toplam altının: {Altın}");
								savaşta = false;
							}
							break;
						case ConsoleKey.D2:
Console.WriteLine($"Çanta: 1- İksir ({IksirSayisi} adet)  2- Pokétopu ({PoketopuSayisi} adet)  3- Geri");							ConsoleKey cantaSecimi = Console.ReadKey(true).Key;
							if (cantaSecimi == ConsoleKey.D1)
							{
								if (IksirSayisi > 0)
								{
									IksirSayisi--;
									PokemonCani += 30;
									if (PokemonCani > 100)
									{
										PokemonCani = 100;
									}
									Console.WriteLine($"İksir kullandın! {PokemonSeçimi}: {PokemonCani} HP | Kalan iksir: {IksirSayisi}");
								}
								else
								{
									Console.WriteLine("İksirin kalmadı!");
									continue;
								}
							}
							else if (cantaSecimi == ConsoleKey.D2)
							{
								if (PoketopuSayisi > 0)
								{
									PoketopuSayisi--;
									Console.WriteLine($"Pokétopu attın! Kalan pokétopu: {PoketopuSayisi}");

									int yakalamaSansi = 30;
									if (vahsiPokemonCani <= 30)
									{
										yakalamaSansi = 70;
									}

									int yakalamaZari = zar.Next(1, 101);
									if (yakalamaZari <= yakalamaSansi)
									{
										Console.WriteLine($"Tebrikler! {vahsiPokemon} yakalandı!");
										if (takim2 == "")
										{
											takim2 = vahsiPokemon;
											can2 = 100;
											Console.WriteLine($"{vahsiPokemon} takımına katıldı!");
										}
										else if (takim3 == "")
										{
											takim3 = vahsiPokemon;
											can3 = 100;
											Console.WriteLine($"{vahsiPokemon} takımına katıldı!");
										}
										else if (takim4 == "")
										{
											takim4 = vahsiPokemon;
											can4 = 100;
											Console.WriteLine($"{vahsiPokemon} takımına katıldı!");
										}
										else if (takim5 == "")
										{
											takim5 = vahsiPokemon;
											can5 = 100;
											Console.WriteLine($"{vahsiPokemon} takımına katıldı!");
										}
										else if (takim6 == "")
										{
											takim6 = vahsiPokemon;
											can6 = 100;
											Console.WriteLine($"{vahsiPokemon} takımına katıldı!");
										}
										else
										{
											Console.WriteLine($"Takımın dolu! {vahsiPokemon} serbest bırakıldı.");
										}
										savaşta = false;
									}
									else
									{
										Console.WriteLine($"{vahsiPokemon} toptan çıktı!");
									}
								}
								else
								{
									Console.WriteLine("Pokétopun kalmadı!");
									continue;
								}
							}
								 else if (cantaSecimi == ConsoleKey.D3)
							{
								Console.WriteLine("Çantayı kapattın.");
								continue;
							}
							else
							{
								Console.WriteLine("Geçersiz seçim!");
								continue;
							}
							break;
						case ConsoleKey.D3:
							Console.WriteLine("Başarıyla kaçtın!");
							savaşta = false;
							break;
						default:
							Console.WriteLine("Geçersiz seçim!");
							continue;

					}
					if (savaşta)
					{
						Console.WriteLine($"{vahsiPokemon} saldırdı!");
						int vahsiHasar = zar.Next(1, 21);
						PokemonCani -= vahsiHasar;
						if (PokemonCani <= 0)
						{
							Console.WriteLine($"{PokemonSeçimi} bayıldı!");
							switch (aktifNo)
							{
								case 1:
									can1 = 0;
									break;
								case 2:
									can2 = 0;
									break;
								case 3:
									can3 = 0;
									break;
								case 4:
									can4 = 0;
									break;
								case 5:
									can5 = 0;
									break;
								case 6:
									can6 = 0;
									break;
							}
							int yedekNo = 0;
							string yedekAdi = "";
							int yedekCan = 0;
							if (takim1 != "" && can1 > 0)
							{
								yedekNo = 1;
								yedekAdi = takim1;
								yedekCan = can1;
							}
							else if (takim2 != "" && can2 > 0)
							{
								yedekNo = 2;
								yedekAdi = takim2;
								yedekCan = can2;
							}
							else if (takim3 != "" && can3 > 0)
							{
								yedekNo = 3;
								yedekAdi = takim3;
								yedekCan = can3;
							}
							else if (takim4 != "" && can4 > 0)
							{
								yedekNo = 4;
								yedekAdi = takim4;
								yedekCan = can4;
							}
							else if (takim5 != "" && can5 > 0)
							{
								yedekNo = 5;
								yedekAdi = takim5;
								yedekCan = can5;
							}
							else if (takim6 != "" && can6 > 0)
							{
								yedekNo = 6;
								yedekAdi = takim6;
								yedekCan = can6;
							}
							if (yedekNo != 0)
							{
								Console.WriteLine($"{yedekAdi} ile devam etmek ister misin? (E/H)");
								ConsoleKey yedekCevap = Console.ReadKey(true).Key;
								if (yedekCevap == ConsoleKey.E)
								{
									aktifNo = yedekNo;
									PokemonSeçimi = yedekAdi;
									PokemonCani = yedekCan;
									Console.WriteLine($"Haydi {PokemonSeçimi}, savaş!");
								}
								else
								{
									yedekNo = 0;
								}
							}
							if (yedekNo == 0)
							{	
								Console.WriteLine("Pokémon merkezine geri dönüyorsun...");
								int kaybedilenAltin = zar.Next(10, 31);
								Altın -= kaybedilenAltin;
								if (Altın < 0)
								{
									Altın = 0;
								}
								Console.WriteLine($"{kaybedilenAltin} altın kaybettin. Kalan altının: {Altın}");
								PokemonCani = 100;
								can1 = 100;
								can2 = 100;
								can3 = 100;
								can4 = 100;
								can5 = 100;
								can6 = 100;
								Horizontal = MerkezX;
								Vertical = MerkezY;
								savaşta = false;
							}

						}
					}
				}
				switch (aktifNo)
				{
					case 1:
						can1 = PokemonCani;
						break;
					case 2:
						can2 = PokemonCani;
						break;
					case 3:
						can3 = PokemonCani;
						break;
					case 4:
						can4 = PokemonCani;
						break;
					case 5:
						can5 = PokemonCani;
						break;
					case 6:
						can6 = PokemonCani;
						break;
				}
				Console.WriteLine("Devam etmek için bir tuşa bas...");
				Console.ReadKey(true);
			}
		}	
	}
}