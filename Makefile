.PHONY: up down migrate test logs

up:
	docker-compose up --build api

down:
	docker-compose down

migrate:
	docker-compose run --rm migrate

test:
	docker-compose run --rm test

logs:
	docker-compose logs -f api
