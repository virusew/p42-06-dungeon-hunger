[09.12.2026 9:12] 2G 4MO: // Действия игрока: шаг, использование предмета, отдых, покупка, продажа.
// Каждый метод возвращает сообщение, которое увидит игрок.

public static class Actions
{
    public const int TrapDamage = 3;            // сколько HP отнимает ловушка

    // Шаг на соседнюю клетку: dx и dy — на сколько меняются x и y (например, шаг вправо — dx = 1, dy = 0).
    //   — в стену пройти нельзя;
    //   — если на клетке живой монстр, игрок не идёт, а бьёт его;
    //   — в выход без ключа пройти нельзя;
    //   — если на клетке лежит предмет, игрок подбирает его;
    //   — если игрок встал на выход, игра выиграна.
    public static string Move(Game game, int dx, int dy)
    {
        Player player = game.Player;
        int newX = player.X + dx;
        int newY = player.Y + dy;

        if (game.Map.IsWall(newX, newY))
            return "Там стена.";

        Monster monster = game.FindMonsterAt(newX, newY);
        if (monster != null)
            return Combat.PlayerAttacks(player, monster);

        bool isExit = game.Map.IsExit(newX, newY);
        if (isExit && !player.Bag.Has(Item.Key))
            return "Выход заперт. Нужен ключ.";

        player.MoveTo(newX, newY);
        DebugLog.Write("игрок на клетке (" + newX + ", " + newY + ")");
        string message = "Вы перешли на клетку (" + newX + ", " + newY + ").";

        if (game.Map.IsTrap(newX, newY))
        {
            player.TakeDamage(TrapDamage);
            message += " Ловушка! -" + TrapDamage + " HP.";
        }

        FloorItem loot = game.FindLootAt(newX, newY);
        if (loot != null)
            message += " " + PickUp(player, loot);

        if (isExit)
        {
            game.Win();
            message += " Вы открыли дверь ключом и вышли из подземелья!";
        }

        return message;
    }

    // Игрок подбирает предмет с пола. Если в сумке нет места, предмет остаётся лежать.
    static string PickUp(Player player, FloorItem loot)
    {
        if (!player.Bag.Add(loot.Item))
            return "Здесь лежит: " + loot.Item.Name + ", но в сумке нет места.";

        loot.Take();
        return "Вы подобрали: " + loot.Item.Name + ".";
    }

    // Игрок использует предмет из сумки. number — номер предмета, как его видит игрок:
    // первый предмет в сумке — номер 1, второй — номер 2 и так далее.
    //   — зелье лечит и исчезает из сумки;
    //   — оружие игрок берёт в руки; оружие, которое было в руках, возвращается в сумку;
    //   — броню игрок надевает; броня, которая была надета, возвращается в сумку;
    //   — ключ использовать нельзя: он сам сработает на выходе.
    public static string UseItem(Game game, int number)
    {
        Player player = game.Player;
        int index = number - 1;                 // в массиве счёт с 0, а игрок считает с 1

        Item item = player.Bag.Get(index);
        if (item == null)
            return "В сумке нет предмета с номером " + number + ".";

        if (item.Kind == Item.Potion)
        {
            player.Bag.RemoveAt(index);
            player.Heal(item.Power);
            return "Вы выпили: " + item.Name + ". Здоровье: " + player.Health + ".";
        }

        if (item.Kind == Item.Weapon)
        {
            Item old = player.Weapon;
            player.Bag.RemoveAt(index);
            player.Equip(item);
            if (old != null)
                player.Bag.Add(old);
            return "Вы взяли в руки: " + item.Name + ". Атака: " + player.Attack + ".";
        }

        if (item.Kind == Item.Armor)
        {
            Item old = player.Shield;
            player.Bag.RemoveAt(index);
            player.Wear(item);
            if (old != null)
                player.Bag.Add(old);
            return "Вы надели: " + item.Name + ". Броня: " + player.Armor + ".";
        }

        if (item.Kind == Item.Food)
            return item.Name + ": еду едят командой eat.";

        return item.Name + ": этот предмет нельзя использовать.";
    }

    public const int RestHealth = 2;            // сколько HP восстанавливает отдых
[09.12.2026 9:12] 2G 4MO: // Отдых: игрок восстанавливает RestHealth HP, но не выше максимума.
    public static string Rest(Game game)
    {
        game.Player.Heal(RestHealth);
        return "Вы отдохнули. Здоровье: " + game.Player.Health + ".";
    }

    // Покупка товара номер number. Покупать можно, только стоя на клетке торговца.
    public static string Buy(Game game, int number)
    {
        Player player = game.Player;
        if (!game.Map.IsShop(player.X, player.Y))
            return "Торговца здесь нет. Он стоит на клетке $.";

        return game.Shop.Buy(player, number);
    }

    // Продажа предмета номер number из сумки торговцу за половину цены (с округлением вниз).
    // Продавать можно, только стоя на клетке торговца. Ключ продать нельзя.
    public static string Sell(Game game, int number)
    {
        Player player = game.Player;
        if (!game.Map.IsShop(player.X, player.Y))
            return "Торговца здесь нет. Он стоит на клетке $.";

        int index = number - 1;                 // в массиве счёт с 0, а игрок считает с 1
        Item item = player.Bag.Get(index);
        if (item == null)
            return "В сумке нет предмета с номером " + number + ".";

        if (item.Kind == Item.Key)
            return "Ключ продать нельзя.";

        int price = item.Price / 2;
        player.Bag.RemoveAt(index);
        player.AddGold(price);
        return "Вы продали: " + item.Name + " за " + price + " зол.";
    }
}