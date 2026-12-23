GREETING ?= Hello
NAME ?= World

greet:
	echo "$(GREETING), $(NAME)!"
	echo "$(BUNDLE)"
	echo "A little info about cwd:"
	ls
	pwd

farewell:
	echo "Goodbye, $(NAME)!"