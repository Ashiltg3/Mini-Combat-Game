using System;



double lvl = 1.0D;
double experience = 0.0D;
double levelUpExp = 100.0D;

int maxPlayerHealth = 100;
int playerHealth = maxPlayerHealth;
int maxMonsterHealth = 100;
int monsterHealth = maxMonsterHealth;

int playerDamageMin = 10;
int playerDamageMax = 26;


Random rnd = new Random();

while (true)
{
  Console.WriteLine("A wild monster appears! Prepare for battle!");

  
  monsterHealth = maxMonsterHealth;
  playerHealth = maxPlayerHealth; 

  while (playerHealth > 0 && monsterHealth > 0)
  {
    Console.WriteLine($" You HP : {playerHealth} | Monster's Health = {monsterHealth}");
    Console.WriteLine("Choose: 1. Attack 2. Heal");
    string input = Console.ReadLine();
    if (!int.TryParse(input, out int optionChoice))
    {
      Console.WriteLine("Invalid choice. Try again.");
      continue;
    }

    switch (optionChoice)
    {
      case 1:
        int playerDamage = rnd.Next(playerDamageMin, playerDamageMax);
        monsterHealth -= playerDamage;
        Console.WriteLine($"You dealt {playerDamage} damage.");
        break;
      case 2:
        if (playerHealth >= maxPlayerHealth)
        {
          Console.WriteLine("Your health is already full.");
        }
        else
        {
          int healAmount = rnd.Next(10, 21);
          playerHealth += healAmount;
          if (playerHealth > maxPlayerHealth)
          {
            playerHealth = maxPlayerHealth;
          }
          Console.WriteLine($"You healed for {healAmount} HP.");
          
        }
        break;
      default:
        Console.WriteLine("Invalid choice. Try again.");
        break;
    }

    if (monsterHealth > 0)
    {
      int monsterDamage = rnd.Next(10, 26);
      playerHealth -= monsterDamage;
      Console.WriteLine($"The monster dealt {monsterDamage} damage to you.");
    }
  }

  if (playerHealth <= 0 && monsterHealth <= 0)
  {
    Console.WriteLine("It's a draw! Both you and the monster have fallen.");
  }
  else if (playerHealth <= 0)
  {
    Console.WriteLine("You have been defeated by the monster.");
  }
  else
  {
    Console.WriteLine("Congratulations! You have defeated the monster.");
    experience += 50.0D;
    Console.WriteLine($"You gained 50 experience points. Total EXP: {experience}");
  }

  if (experience >= levelUpExp)
  {
    lvl++;
    experience -= levelUpExp;
    levelUpExp *= 1.5;
    
    maxPlayerHealth += 5;
    playerHealth = maxPlayerHealth;
    Console.WriteLine($"Your max health has increased to {maxPlayerHealth}.");
    playerDamageMin += 2;
    playerDamageMax += 2;
    Console.WriteLine($"Congratulations! You've reached level {lvl}!");
  }

  Console.WriteLine("Do you want to play again? (yes/no)");
  string playAgain = Console.ReadLine().ToLower();
  if (playAgain != "yes")
  {
    break;
  }
}