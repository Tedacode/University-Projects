# director.py

class MealDirector:
    def __init__(self, builder=None):
        self.builder = builder

    def make_full_meal(self):
        return (self.builder
                .set_main_dish()
                .set_side_dish()
                .set_drink()
                .set_dessert()
                .build())

    def make_meal_no_dessert(self):
        return (self.builder
                .set_main_dish()
                .set_side_dish()
                .set_drink()
                .build())