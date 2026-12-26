using OpenQA.Selenium;

namespace ECommerceAutomation.Pages
{
    public class LoginPage : BasePage
    {
        // Define the username input field locator
        private readonly By UsernameField = By.Id("user-name");
        // Define the password input field locator
        private readonly By PasswordField = By.Id("password");
        // Define the login button locator
        private readonly By LoginButton = By.Id("login-button");
        // Define the login error message locator
        private readonly By ErrorMessage = By.CssSelector("[data-test='error']");

        // Initialize the LoginPage with the browser driver
        public LoginPage(IWebDriver driver) : base(driver)
        {
        }

        // Enter the username and password, then click the login button
        public void Login(string username, string password)
        {
            // Enter the username
            EnterText(UsernameField, username);
            // Enter the password
            EnterText(PasswordField, password);
            // Click the login button
            Click(LoginButton);
        }

        // Retrieve the login error message
        public string GetErrorMessage()
        {
            return GetText(ErrorMessage);
        }

        // Check whether the login error message is displayed
        public bool IsErrorMessageDisplayed()
        {
            return IsElementDisplayed(ErrorMessage);
        }

        // Check whether the login page is displayed
        public bool IsLoginPageDisplayed()
        {
            return IsElementDisplayed(LoginButton);
        }
    }
}