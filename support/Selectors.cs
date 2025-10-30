namespace QaTaskCSharp.Support;

internal static class Selectors
{
    public static class TextFields
    {
        public const string Username = "#user-name";
        public const string Password = "#password";
        public const string FirstName = "[data-test=\"firstName\"]";
        public const string LastName = "[data-test=\"lastName\"]";
        public const string PostCode = "[data-test=\"postalCode\"]";
    }

    public static class Buttons
    {
        public const string Login = "#login-button";
        public const string AddBackpackToCart = "[data-test=\"add-to-cart-sauce-labs-backpack\"]";
        public const string AddBikeLightToCart = "[data-test=\"add-to-cart-sauce-labs-bike-light\"]";
        public const string AddOnesieToCart = "[data-test=\"add-to-cart-sauce-labs-onesie\"]";
        public const string Checkout = "[data-test=\"checkout\"]";
        public const string Continue = "[data-test=\"continue\"]";
        public const string Finish = "[data-test=\"finish\"]";
    }

    public static class Links
    {
        public const string ShoppingCart = "[data-test=\"shopping-cart-link\"]";
    }

    public static class Containers
    {
        public const string ShoppingCart = "[data-test=\"shopping_cart_container\"]";
        public const string ShoppingCartBadge = "[data-test=\"shopping-cart-badge\"]";
        public const string CheckoutComplete = "[data-test=\"complete-header\"]";
    }
}
