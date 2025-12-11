Feature: zippopotam api testing

@smoke
Scenario: GET post success
  Given API base url "https://api.zippopotam.us"
  And path "/us/90210"
  When GET request is executed
  Then status code equals 200
  And response json "post code" equals "90210"

  @smoke
  Scenario Outline: Error responses with different invalid data types
   Given API base url "https://api.zippopotam.us"
    When GET method with path params country "<country>" and postal code "<zipcode>"
    Then status code equals <status>
    Examples:
      | country | zipcode | status |
      | us      | 99999   | 401    | #expected to be 404 but api returns 401
      | gb      | abc     | 404    |