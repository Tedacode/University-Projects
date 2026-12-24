# main.py
from builders   import KidsMealBuilder, PremiumMealBuilder
from director   import MealDirector
from decorators import MealWrapper, ExtraCheese, CrispyBacon, BBQSauce

director = MealDirector()

#  1. Kids Meal (full) 
print("=== Kids Meal ===")
director.builder = KidsMealBuilder()
print(director.make_full_meal())

#  2. Premium Meal (no dessert) 
print("\n=== Premium Meal (no dessert) ===")
director.builder = PremiumMealBuilder()
print(director.make_meal_no_dessert())

#  3. Decorator  stack add-ons on a Kids Meal 
print("\n=== Kids Meal + Add-ons ===")
director.builder = KidsMealBuilder()
meal    = director.make_full_meal()
wrapped = BBQSauce(CrispyBacon(ExtraCheese(MealWrapper(meal))))
print(wrapped)