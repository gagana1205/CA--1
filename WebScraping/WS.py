import requests
from bs4 import BeautifulSoup
import csv

# Website to scrape
url = "https://books.toscrape.com/catalogue/category/books/travel_2/index.html"

# Get the webpage
response = requests.get(url)

if response.status_code == 200:
    soup = BeautifulSoup(response.text, "html.parser")

    books = soup.find_all("article", class_="product_pod")

    book_list = []

    for book in books:
        title = book.h3.a["title"]
        price = book.find("p", class_="price_color").text
        rating_class = book.find("p", class_="star-rating")["class"]
        rating = rating_class[1]
        book_list.append([title, price, rating])

    # Save to CSV
    with open("books.csv", "w", newline="", encoding="utf-8") as file:
        writer = csv.writer(file)
        writer.writerow(["Title", "Price", "Rating"])
        writer.writerows(book_list)

    print("Data saved to books.csv")

else:
    print("Failed to load page")