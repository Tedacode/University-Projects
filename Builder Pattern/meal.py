# meal.py

class Meal:
    def __init__(self):
        self.name      = "Meal"
        self.main_dish = None
        self.side_dish = None
        self.drink     = None
        self.dessert   = None

    def __str__(self):
        sep = "-" * 36
        return (
            f"\n{sep}\n"
            f"  🍽️  {self.name}\n"
            f"{sep}\n"
            f"  Main   : {self.main_dish  or '—'}\n"
            f"  Side   : {self.side_dish  or '—'}\n"
            f"  Drink  : {self.drink      or '—'}\n"
            f"  Dessert: {self.dessert    or '—'}\n"
            f"{sep}"
        )