World Explorer

Features
Country list with flags, search by name, region filter and sorting (name, population, area)
Detail page for each country: capital, region, population, area, languages, currencies, coordinates and borders
Favourite countries, saved between sessions
Two-country comparison
Geography quiz with six question types (flag, capital, largest population, largest area, region, currency)
Quiz results saved, with games played, best score, average score and recent results
Settings: dark theme, area units km² or square miles remember filters, questions per quiz, quiz difficulty


Country data is downloaded with HttpClient from the supplied dataset:
https://raw.githubusercontent.com/DonH-ITS/jsonfiles/main/countries-2026.json

Cached country data	countries.json in the app data folder
Favourite countries	favourites.json in the app data folder
Quiz results	results.json in the app data folder
Last used region and sort	Preferences
User settings	Preferences
Project structure
MainPage - country list, search, filter and sort
DetailsPage - country details and favourite button
FavouritesPage - saved favourite countries
ComparePage - side by side comparison of two countries
QuizPage - geography challenge and statistics
SettingsPage - user settings
Country.cs, Question.cs, QuizResult.cs - data models
CountryService, FavouritesService, ResultsService, QuizGenerator, AppSettings - services and logic