Feature: ProblemUserRemove
  As a tester
  I want to test remove operation for problem_user
  So that UI defects are detected

  @variant25
  Scenario: Attempt to remove Sauce Labs Backpack from cart
    Given User opens page "https://www.saucedemo.com/"
    When User logs in with username "problem_user" and password "secret_sauce"
    Then Inventory page is loaded
    When User adds item "Sauce Labs Backpack" to cart
    Then Cart badge count equals 1
    When User clicks remove button for item "Sauce Labs Backpack"
    Then Remove button and cart state are verified