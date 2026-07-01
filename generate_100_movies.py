import sqlite3
import random

platforms = ['Netflix', 'Prime', 'Disney+']
genres = ['Action/Sci-Fi', 'Drama', 'Comedy', 'Thriller', 'Romance', 'Animation/Adventure', 'Horror', 'Documentary', 'Fantasy', 'Crime/Drama']
directors = ['Steven Spielberg', 'Christopher Nolan', 'Martin Scorsese', 'Quentin Tarantino', 'James Cameron', 'Ridley Scott', 'Peter Jackson', 'David Fincher', 'Denis Villeneuve', 'Greta Gerwig', 'Bong Joon-ho', 'Jordan Peele', 'Guillermo del Toro', 'Jon Favreau', 'Taika Waititi', 'Ryan Coogler', 'Patty Jenkins', 'Chloe Zhao', 'Rian Johnson', 'Edgar Wright']

adjectives = ['The Last', 'Dark', 'Hidden', 'Silent', 'Lost', 'Golden', 'Crimson', 'Midnight', 'Shattered', 'Endless', 'Fallen', 'Rising', 'Secret', 'Echoing', 'Frozen', 'Burning', 'Electric', 'Neon', 'Hollow', 'Quantum']
nouns = ['Kingdom', 'Shadow', 'Legacy', 'Prophecy', 'Horizon', 'Echo', 'Requiem', 'Chronicle', 'Paradox', 'Mirage', 'Frontier', 'Vanguard', 'Enigma', 'Odyssey', 'Utopia', 'Abyss', 'Galaxy', 'Empire', 'Dream', 'Nexus']

conn = sqlite3.connect('project.db')
cursor = conn.cursor()

# Get current max ID
cursor.execute('SELECT MAX(movie_id) FROM streaming_catalog')
max_id = cursor.fetchone()[0]
if max_id is None:
    max_id = 2000
else:
    max_id = max(2000, max_id)

new_movies = []
for i in range(1, 101):
    movie_id = max_id + i
    title = f"{random.choice(adjectives)} {random.choice(nouns)}"
    # occasionally add a number or sub-title
    if random.random() > 0.8:
        title += f" {random.randint(2, 4)}"
    elif random.random() > 0.8:
        title += f": {random.choice(nouns)}"
    
    platform = random.choice(platforms)
    genre = random.choice(genres)
    year = random.randint(2010, 2024)
    director = random.choice(directors)
    rating = round(random.uniform(6.5, 9.5), 1)
    duration = random.randint(85, 180)
    
    new_movies.append((movie_id, title, platform, genre, year, director, rating, duration))

cursor.executemany('''
    INSERT INTO streaming_catalog (movie_id, title, platform, genre, release_year, director, imdb_rating, duration_mins)
    VALUES (?, ?, ?, ?, ?, ?, ?, ?)
''', new_movies)

conn.commit()
conn.close()

print(f"Successfully added 100 new movies/TV series. Latest ID: {max_id + 100}")
