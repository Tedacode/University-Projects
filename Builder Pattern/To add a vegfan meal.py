class VeganMealBuilder(MealBuilder):
    def set_main_dish(self):
        self._meal.name      = "Vegan Meal"
        self._meal.main_dish = "Beyond Burger ($8.99 | 430 kcal)"
        return self
    # ... set_side_dish, set_drink, set_dessert