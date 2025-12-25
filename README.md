# GitHub User Activity CLI

A command-line tool to fetch and display recent activity of a GitHub user using the GitHub API.

This project is part of the [roadmap.sh Backend Projects](https://roadmap.sh/projects/github-user-activity).

## Features

- 📊 Fetch recent activity for any GitHub user
- 🎯 Display different event types (push, issues, pull requests, etc.)
- 💻 Simple command-line interface
- ⚡ Fast and lightweight

## Prerequisites

- .NET 10 SDK installed on your machine
- Internet connection to access GitHub API

## Installation

Clone this repository:
```bash
git clone https://github.com/YOUR_USERNAME/github-user-activity.git
cd github-user-activity
```

## Usage

Run the program with a GitHub username:

```bash
dotnet run program.cs -- <username>
```

### Example:

```bash
dotnet run program.cs -- gaearon
```

## Event Types Supported

The tool displays various GitHub event types:
- **PushEvent**: Commits pushed to a repository
- **IssuesEvent**: Issues opened or closed
- **PullRequestEvent**: Pull requests opened, closed, or merged
- **WatchEvent**: Repository starred
- **ForkEvent**: Repository forked
- **CreateEvent**: Branch or repository created

## API Reference

This project uses the [GitHub Events API](https://docs.github.com/en/rest/activity/events):
```
https://api.github.com/users/{username}/events
```
## Technologies Used

- **Language**: C#
- **Framework**: .NET
- **API**: GitHub REST API

## Contributing

Feel free to fork this project and submit pull requests for any improvements!

## License

This project is open source and available under the [MIT License](LICENSE).

## Acknowledgments

- Project inspired by [roadmap.sh](https://roadmap.sh/projects/github-user-activity)
- Thanks to GitHub for providing the free API

---

⭐ If you found this helpful, please star this repository!