# Password Strength Checker 🔐🧪

Today you’ll build a small piece of logic and then **unit test it**.

The goal is not “password security”. The goal is to practice:

* writing a small unit of work (one method)
* testing return values (score)
* testing exceptions (without try/catch)
* using `[Fact]` and `[Theory]` appropriately

## Your Task

You are going to create a class called `PasswordStrength` with one method:

```csharp
public static int Check(string password)
```

This method returns a **score from 0 to 4**.

## Rules (Score 0..4)

Each rule that passes adds **1 point**.

1. **Length**
   Password must be at least **8 characters**.

2. **Number**
   Password must contain **at least one digit**.

3. **Special character**
   Password must contain **at least one special character**.

4. **Case mix**
   Password must contain **at least one uppercase** and **at least one lowercase** letter.

## Error Case (Exception)

If the password is **null or empty**, throw a custom exception:

* `PasswordException`
* message: `"Password cannot be empty."`

Important: we are only throwing for *unusable input*.

Everything else returns a score.

## Hint: Exploring `char` helpers

You don’t need regex for this activity.

Explore what’s available on `char`:

* `char.IsUpper(...)`
* `char.IsLower(...)`
* `char.IsDigit(...)`
* `char.IsLetterOrDigit(...)`

The special character rule can be solved by checking for a character that is **not** a letter or digit.

## Unit Tests

Create a test class (same folder/namespace pattern you’ve been using).

### 1. Empty password should throw

* Use `Assert.Throws<PasswordException>(...)`
* Remember: you must pass a lambda `() => ...` so the test runner can catch the exception instead of crashing.

### 2. Score tests (separate by condition)

Write tests that verify the score increases as rules are met.

Example progression (your choice of passwords, but keep it clear):

* Score 0: meets none of the rules (but not empty)
* Score 1: length only
* Score 2: length + digit
* Score 3: length + digit + special
* Score 4: length + digit + special + case mix

You can use `[Fact]` for each condition.

Optional: use `[Theory]` for one category (for example, multiple “digit” cases).

## Example Outcomes

These are examples, not required inputs:

* `"abc"` → 0
* `"abcdefgh"` → 1
* `"abcd3fgh"` → 2
* `"abcd3fgh!"` → 3
* `"Abcd3fgh!"` → 4

Empty / null should throw.

## Bonus (Optional): Improvement Messages

Right now, a score tells you **how strong** the password is, but not **how to improve it**.

Bonus idea (do not test this today):

* Print suggestions to the console:

  * “Add a digit”
  * “Add a special character”
  * “Use both uppercase and lowercase”
  * “Use at least 8 characters”

This is a good extension, but we are keeping unit tests focused on the score and exception mechanics.

## Reminders

* Keep your method small and focused.
* Don’t use try/catch in tests - use `Assert.Throws` instead.
* Separate tests by rule so failures are easy to understand.
* The goal is clarity, not cleverness.
