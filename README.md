# Hacker News API Top Stories

## Overview
This API uses the [Hacker News API](https://hacker-news.firebaseio.com/v0/) to obtain the top stories from Hacker News, sorted by their score in a descending order. In order to avoid overloading the original Hacker News API this application keeps a local cache of all previously viewed stories. The cache is stored inside an SQL Server database.

## Running the application
There are several ways of running this application:

### Run inside Visual Studio
Simply load the HackerNewsApi.slnx solution inside Visual Studio (version 2026 was used to create this project) and press F5 to start a debug instance

### Deploy in IIS
1. Open a command line window, navigate to the project directory and type the following command:
```
dotnet publish --configuration Release
```
2. Move the contents of the bin/Release/net10.0/publish folder to the IIS site folder on the server, which is the site's Physical path in IIS Manager.

## Configure the database for caching
In order to take advantage of story caching, you need to specify the connection string in the `appsettings.json` file. A sample connection string is specified inside the `ConnectionStrings` section.
```
  "ConnectionStrings": {
    "HackerNewsDatabaseConnectionString": "Server=(localdb)\\mssqllocaldb;Database=HackerNewsDb;Trusted_Connection=True;MultipleActiveResultSets=true"
  },
```
This connection string points to the LocalDB, you need to replace it with one that points to the database where you want to store the cache.

Once you do that, you need to initialize the database. Open a command line window, navigate to the project directory and type
```
dotnet ef migrations add initCreate
```
This will initialize the database under the name `HackerNewsDb` inside the `HackerNewsItems` table. The table structure is as follows:

Name | Data type | Description
-----|-----------|------------
Id | int | Id of the story obtained from the Hacker News API (Primary Key)
Title | nvarchar(max) | Title of the story
Uri | nvarchar(max) | The URL address that links to the full contents of the story
PostedBy | nvarchar(max) | Username of the item's author
Time | datetime2(7) | The creation date of the item
Score | int | The story's score
CommentCount | int | The total comment count for a given story

The timeout of the cache is stored inside `appsettings.json` under the `CachingTimeInDays` parameter. By default, this parameter's value is set to 2, which means an individual query item will be downloaded from the API and updated in cache once it's older than the amount of days specified by the `CachingTimeInDays` parameter.

## Using the API
Here is an example of using the API, assuming the web service is hosted on your local machine, and available under the `localhost` url.

Example: `https://localhost:<port>/HackerNews/count`

This API returns following fields for each story:

Field | Description
------|------------
title | Title of the story
uri | The URL address that links to the full contents of the story
postedBy | Username of the item's author
time | The creation date of the item in [round-trip](https://learn.microsoft.com/en-us/dotnet/standard/base-types/standard-date-and-time-format-strings#Roundtrip) format
score | The story's score
commentCount | The total comment count for a given story

Sample result:
```javascript
[
    {
        "title": "Google Titans architecture, helping AI have long-term memory",
        "uri": "https://research.google/blog/titans-miras-helping-ai-have-long-term-memory/",
        "postedBy": "Alifatisk",
        "time": "2025-12-07T13:23:45.0000000+01:00",
        "score": 313,
        "commentCount": 99
    },
    {
        ...
    }
]
```

By default, if you do not specify the `count` value, API returns the top 10 current stories. The maximum amount of stories you can download is 500, the minimum is 1.

Example: this call will return the details for top 3 stories, assuming the API is accessible under following URL: https://localhost:44319/

`https://localhost:44319/HackerNews/3`

Sample result:

```javascript
[
    {
        "title": "I failed to recreate the 1996 Space Jam Website with Claude",
        "uri": "https://j0nah.com/i-failed-to-recreate-the-1996-space-jam-website-with-claude/",
        "postedBy": "thecr0w",
        "time": "2025-12-07T18:18:54.0000000+01:00",
        "score": 163,
        "commentCount": 124
    },
    {
        "title": "The C++ standard for the F-35 Fighter Jet [video]",
        "uri": "https://www.youtube.com/watch?v=Gv4sDL9Ljww",
        "postedBy": "AareyBaba",
        "time": "2025-12-07T19:07:06.0000000+01:00",
        "score": 91,
        "commentCount": 91
    },
    {
        "title": "Evidence from the One Laptop per Child Program in Rural Peru",
        "uri": "https://www.nber.org/papers/w34495",
        "postedBy": "danso",
        "time": "2025-12-07T20:56:03.0000000+01:00",
        "score": 3,
        "commentCount": 0
    }
]
```

## Future improvements

The stories are cached using an SQL Server database. Since there's an ICache interface abstracting the caching operation, the application could be extended to provide multiple caching providers, for instance im-memory caching, or caching data inside files.
The output could be further improved by adding paging or filtering, introducing optional query parameters to control that.