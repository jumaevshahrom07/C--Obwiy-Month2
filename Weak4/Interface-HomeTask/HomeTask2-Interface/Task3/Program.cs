using Task3;

BanksAccount account = new BanksAccount(777, "Shahrom Jumaev", 555);

account.PrintStatement();

account.TopUp(300);
account.Withdraw(100);
account.Withdraw(800);

account.PrintStatement();