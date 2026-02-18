# Unit Testing in C# with xUnit

In Moodle the testing framework of choice is NUnit, its equally as popular as xUnit, I just prefer xUnit.

## Overview

This lesson focuses on **unit testing in C# using xUnit**.

We are testing a simple `FizzBuzzConverter` class, but the real goal is to understand:

* What a unit test actually is
* How tests act as *clients* of your code
* The AAA pattern (Arrange, Act, Assert)
* The difference between `[Fact]` and `[Theory]`
* How exception testing works
* Why lambdas (`() =>`) are required in exception assertions
* How the test project relates to the source project

# 1. What Is a Unit Test?

A **unit test** verifies the behavior of a small, isolated unit of logic.

In this case:

```
FizzBuzzConverter.Convert(int number)
```

The test project:

* References the main project
* Does not know implementation details
* Only verifies observable behavior

The test project is a **consumer (client)** of your code.

This is important:

> Tests verify contracts, not implementation.

# 2. The AAA Pattern

All tests follow the same structure:

```csharp
// Arrange
// Act
// Assert
```

### Arrange

Set up input values and expected results.

### Act

Execute the method being tested.

### Assert

Verify that the result matches the expectation.

This pattern forces clarity and discipline.

# 3. `[Fact]` vs `[Theory]`

## `[Fact]`

A `[Fact]` represents a **single scenario**.

Example:

* 3 should return "Fizz"

One input.
One expected outcome.

## `[Theory]`

A `[Theory]` allows parameterized testing.

Example:

```csharp
[Theory]
[InlineData(5)]
[InlineData(10)]
```

This runs the same test multiple times with different inputs.

You use `[Theory]` when:

* The behavior is identical
* Only the input values change

Fizz and Buzz rules are good examples.

# 4. Why We Sometimes Keep Tests Separate

We demonstrated a "full suite" theory:

```csharp
[Theory]
[InlineData(1, "1")]
[InlineData(3, "Fizz")]
...
```

This is compact and powerful.

However, in real-world systems we often still separate tests by rule:

* NonFizz
* Fizz
* Buzz
* FizzBuzz
* Exception cases

Why?

Because when a test fails, smaller tests make it clearer **which rule broke**.

Clarity > cleverness.

# 5. Testing Exceptions (Important)

Exception testing works differently from normal result testing.

If we simply did this:

```csharp
FizzBuzzConverter.Convert(69);
```

The exception would propagate and crash the test runner.

Instead we write:

```csharp
Assert.Throws<MemeDetectedException>(() => FizzBuzzConverter.Convert(69));
```

## Why the `() =>`?

This is a **lambda expression**.

It creates a function *without executing it immediately*.

Without the lambda:

```csharp
Assert.Throws<MemeDetectedException>(
    FizzBuzzConverter.Convert(69)
);
```

The method would execute immediately, the exception would escape,
and the test framework would never get the chance to inspect it.

The lambda delays execution.

Conceptually, xUnit does something like:

```csharp
try
{
    action();   // your lambda
}
catch (Exception ex)
{
    // verify type
}
```

This allows:

* The exception to be captured
* Its type to be verified
* The message to be inspected
* The test runner to continue safely

# 6. Delegates and `Func`

When you write:

```csharp
() => FizzBuzzConverter.Convert(input)
```

You are creating a delegate.

More specifically, something like:

```csharp
Func<string> action = () => FizzBuzzConverter.Convert(input);
```

This connects to:

* Delegates
* Higher-order functions
* Framework-level abstraction
* How extension methods and LINQ work internally

# 7. Why Tests Matter

Unit tests provide:

* Confidence when refactoring
* Protection against regression
* Clear behavioral documentation
* Separation between logic and consumers

# 8. Project Structure

The test project:

* References the source project
* Lives in a matching namespace
* Mirrors structure for clarity

# 9. Running Tests

Using the .NET CLI:

```
dotnet test
```

You can also just use the Testing sidebar in VSCode.

# 10. Small Note: String Manipulation

At the end of the lesson we briefly touched on string manipulation.

Important ideas:

* Strings are immutable
* Methods return new strings
* Normalize first (e.g., `ToLowerInvariant()`)
* Format later (e.g., `ToTitleCase`)
* `Split` → collection
* `Select` → transform
* `Join` → rebuild

These concepts connect directly to:

* Data normalization
* Input validation
* LINQ
* Extension methods
* Delegates

# Final Takeaway

Today was not about FizzBuzz.

It was about:

* Behavioral contracts
* Client vs implementation separation
* Parameterized testing
* Exception handling through delegates
* How C# uses functions as values
