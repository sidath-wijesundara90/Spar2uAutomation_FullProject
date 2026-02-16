
Feature: Guest User Purchase Flow

  Scenario: Guest user completes checkout flow
    Given User is on SPAR2U homepage
    When User searches for "Milk"
    And User adds first product to cart
    And User proceeds to checkout
    Then User fills guest checkout details
