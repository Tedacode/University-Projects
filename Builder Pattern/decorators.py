# decorators.py

# ----- Base wrapper -------------
class MealWrapper:
    def __init__(self, meal):
        self._meal = meal

    @property
    def description(self):
        return self._meal.name

    def __str__(self):
        return f"  🛒  {self.description}"


# ---- Abstract add-on -------
class AddOn:
    def __init__(self, component):
        self._component = component

    @property
    def description(self):
        return f"{self._component.description} + {self.label}"

    def __str__(self):
        return f"  🛒  {self.description}"


#-------Concrete add-ons --------------
class ExtraCheese(AddOn):
    label = "Extra Cheese  (+$0.79)"

class CrispyBacon(AddOn):
    label = "Crispy Bacon  (+$1.29)"

class BBQSauce(AddOn):
    label = "BBQ Sauce     (+$0.49)"