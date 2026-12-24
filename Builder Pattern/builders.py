# builders.py
from abc import ABC, abstractmethod
from meal import Meal


# ---------Abstract Builder -----------
class MealBuilder(ABC):
    def __init__(self):
        self._meal = Meal()

    def build(self):
        meal, self._meal = self._meal, Meal()  # reset for reuse
        return meal

    @abstractmethod
    def set_main_dish(self): ...
    @abstractmethod
    def set_side_dish(self): ...
    @abstractmethod
    def set_drink(self):     ...
    @abstractmethod
    def set_dessert(self):   ...


# -------Kids Meal ----------------
class KidsMealBuilder(MealBuilder):
    def set_main_dish(self):
        self._meal.name      = "Kids Meal"
        self._meal.main_dish = "Mini Cheeseburger  ($3.99 | 380 kcal)"
        return self

    def set_side_dish(self):
        self._meal.side_dish = "Small French Fries ($1.49 | 230 kcal)"
        return self

    def set_drink(self):
        self._meal.drink     = "Apple Juice Box    ($0.99 |  90 kcal)"
        return self

    def set_dessert(self):
        self._meal.dessert   = "Ice Cream Cup      ($1.29 | 150 kcal)"
        return self


#-------Premium Meal------------------------
class PremiumMealBuilder(MealBuilder):
    def set_main_dish(self):
        self._meal.name      = "Premium Meal"
        self._meal.main_dish = "Angus Ribeye Steak     ($24.99 | 820 kcal)"
        return self

    def set_side_dish(self):
        self._meal.side_dish = "Truffle Parmesan Fries ($ 6.49 | 410 kcal)"
        return self

    def set_drink(self):
        self._meal.drink     = "Sparkling Water        ($ 3.99 |   0 kcal)"
        return self

    def set_dessert(self):
        self._meal.dessert   = "Creme Brulee           ($ 7.99 | 340 kcal)"
        return self