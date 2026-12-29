# Contributing

Looking to contribute something? **Here's how you can help.**

Please take a moment to review this document in order to make the contribution
process easy and effective for everyone involved.

Following these guidelines helps to communicate that you respect the time of
the developers managing and developing this open source project. In return,
they should reciprocate that respect in addressing your issue or assessing
patches and features.

## Development Environment Setup

### Prerequisites

- [Git](https://git-scm.com/) to clone the repository.
- For the Dev Container: [VS Code](https://code.visualstudio.com/),
  [Docker Desktop](https://www.docker.com/products/docker-desktop/) (or Docker
  Engine), and the [Dev Containers extension](https://marketplace.visualstudio.com/items?itemName=ms-vscode-remote.remote-containers).
- For a local setup: the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0),
  version 10.0.405. The repository pins this SDK in [`global.json`](./global.json);
  installing only the .NET runtime is not enough.

### 🐳 Recommended: Using Dev Container

The Dev Container provides a consistent environment across Windows, macOS, and
Linux. Clone the repository and open its folder in VS Code:

```bash
git clone https://github.com/candoumbe/Candoumbe.Types.git
cd Candoumbe.Types
code .
```

When prompted, choose **Reopen in Container**. The first container build downloads
the image and restores the project tools and dependencies; subsequent starts are
faster. You do not need to install the .NET SDK on the host.

The Dev Container configuration reads `.devcontainer/.env`, which is intentionally
not tracked by Git. If it is missing from your clone, ask a maintainer for the
required local file. Do not commit environment files or credentials.

### 💻 Local Setup (Alternative)

If you prefer to work directly on your machine, clone the repository and verify
that the pinned SDK is selected:

```bash
git clone https://github.com/candoumbe/Candoumbe.Types.git
cd Candoumbe.Types
dotnet --version
```

`dotnet --version` should report `10.0.405`. Then restore and build the solution:

```bash
dotnet restore Candoumbe.Types.slnx
dotnet build Candoumbe.Types.slnx --no-restore
```

The repository's `build.sh` (or `build.cmd` on Windows) restores the pinned local
.NET tools automatically. To run the same compile and unit-test pipeline used by
the project, use:

```bash
./build.sh UnitTests
```

On Windows, run `.\build.cmd UnitTests` from Command Prompt or PowerShell.
Alternatively, with .NET SDK 10, run tests directly with:

```bash
dotnet test --solution Candoumbe.Types.slnx
```

## Using the issue tracker

The issue tracker is the preferred channel for [bug reports](#bug-reports),
[features requests](#feature-requests) and
[submitting pull requests](#pull-requests), but please respect the
following restrictions:

* Please **do not** use the issue tracker for personal support requests.  Stack
  Overflow is a better place to get help.

* Please **do not** derail or troll issues. Keep the discussion on topic and
  respect the opinions of others.

* Please **do not** open issues or pull requests which *belongs to* third party
  components.


## Bug reports

A bug is a _demonstrable problem_ that is caused by the code in the repository.
Good bug reports are extremely helpful, so thanks!

Guidelines for bug reports:

1. **Use the GitHub issue search** &mdash; check if the issue has already been
   reported.

2. **Check if the issue has been fixed** &mdash; try to reproduce it using the
   latest `develop` branch in the repository.

3. **Isolate the problem** &mdash; ideally create an
   [SSCCE](http://www.sscce.org/) and a live example.
   Uploading the project on cloud storage (OneDrive, DropBox, et el.)
   or creating a sample GitHub repository is also helpful.


A good bug report shouldn't leave others needing to chase you up for more
information. Please try to be as detailed as possible in your report. What is
your environment? What steps will reproduce the issue? What browser(s) and OS
experience the problem? Do other browsers show the bug differently? What
would you expect to be the outcome? All these details will help people to fix
any potential bugs.

Example:

> Short and descriptive example bug report title
>
> A summary of the issue and the Visual Studio, browser, OS environments
> in which it occurs. If suitable, include the steps required to reproduce the bug.
>
> 1. This is the first step
> 2. This is the second step
> 3. Further steps, etc.
>
> `<url>` - a link to the project/file uploaded on cloud storage or other publicly accessible medium.
>
> Any other information you want to share that is relevant to the issue being
> reported. This might include the lines of code that you have identified as
> causing the bug, and potential solutions (and your opinions on their
> merits).


## Feature requests

Feature requests are welcome. But take a moment to find out whether your idea
fits with the scope and aims of the project. It's up to *you* to make a strong
case to convince the project's developers of the merits of this feature. Please
provide as much detail and context as possible.


## Pull requests

Good pull requests, patches, improvements and new features are a fantastic
help. They should remain focused in scope and avoid containing unrelated
commits.

**Please ask first** before embarking on any significant pull request (e.g.
implementing features, refactoring code, porting to a different language),
otherwise you risk spending a lot of time working on something that the
project's developers might not want to merge into the project.

Please adhere to the [coding guidelines](#code-guidelines) used throughout the
project (indentation, accurate comments, etc.) and any other requirements
(such as test coverage).

Adhering to the following process is the best way to get your work
included in the project:

1. [Fork](http://help.github.com/fork-a-repo/) the project, clone your fork,
   and configure the remotes:

   ```bash
   git clone https://github.com/<your-username>/Candoumbe.Types.git
   cd Candoumbe.Types
   git remote add upstream https://github.com/candoumbe/Candoumbe.Types.git
   ```

2. If you cloned a while ago, get the latest changes from upstream:

   ```bash
   git fetch upstream
   ```

3. Create a topic branch from the project's development branch, `develop`:

   ```bash
   git switch -c feature/<topic-branch-name> upstream/develop
   ```

4. Commit your changes in logical chunks. Please adhere to these [git commit
   message guidelines](https://www.conventionalcommits.org/) and keep commits
   focused. Use Git's
   [interactive rebase](https://git-scm.com/docs/git-rebase#_interactive_mode)
   to tidy up commits before publishing them. For example:
   `fix(calendar): correct range intersection (#123)`.

5. Locally merge (or rebase) the upstream development branch into your topic branch:

   ```bash
   git fetch upstream
   git rebase upstream/develop
   ```

6. Push your topic branch up to your fork:

   ```bash
   git push origin <topic-branch-name>
   ```

7. [Open a Pull Request](https://help.github.com/articles/using-pull-requests/)
    with a clear title and description against the `develop` branch.


## Code guidelines

- Always use proper indentation.
- In Visual Studio under `Tools > Options > Text Editor > C# > Advanced`, make sure
  `Place 'System' directives first when sorting usings` option is enabled (checked).
- Before committing, organize usings for each updated C# source file. Either you can
  right-click editor and select `Organize Usings > Remove and sort` OR use extension
  like [BatchFormat](http://visualstudiogallery.msdn.microsoft.com/a7f75c34-82b4-4357-9c66-c18e32b9393e).
- Before committing, run Code Analysis in `Debug` configuration and follow the guidelines
  to fix CA issues. Code Analysis commits can be made separately.
- `var` keyword is only allowed when used with anonymous type. 
- A method should have one entry point and one exit

Instead of

``` csharp
public void myMethod()
{
    if (conditionA)
    {
        return aValue;
    }

    if (conditionB)
    {
        return anotherValue;
    }
}

```

should be rewritten to

``` csharp
public void myMethod()
{
    int result;
    if (conditionA)
    {
        result = aValue;
    }

    if (conditionB)
    {
        result = anotherValue;
    }

    return result;
}

```

A code with one exit point is easier to read as we are assured to not miss it.