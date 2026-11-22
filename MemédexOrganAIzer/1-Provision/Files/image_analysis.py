import sys
import time
from clip_interrogator import Config, Interrogator, LabelTable, load_list
from PIL import Image
from pathlib import Path
import torch.nn.functional as F

class ImageAnalysis():
	def __init__(self, clip_model_name: str="ViT-L-14/openai", caption_model_name: str="blip-large", data_path: str=""):
		
		self.config = Config() 
		
		self.config.clip_model_name = clip_model_name
		if self.is_blank(self.config.clip_model_name):
			self.config.clip_model_name = 'ViT-L-14/openai' #@param ["ViT-L-14/openai", "ViT-H-14/laion2b_s32b_b79k"]
		
		self.config.caption_model_name = caption_model_name
		if self.is_blank(self.config.caption_model_name):
			self.config.caption_model_name = 'blip-large' #@param ["blip-base", "blip-large", "git-large-coco"]
		
		self.config.data_path = data_path
		if self.is_blank(self.config.data_path):
			self.config.data_path = Path(__file__).parent.absolute().joinpath('data')
		
		self.ci = Interrogator(self.config)
		
		self.load_ranking_tables()
		
		return
	
	def is_blank(self, s):
		return s in (None, '') or not s.strip()
	   
	def load_ranking_tables(self):
		start_time = time.time()
		
		self.ci._prepare_clip()

		self.table_attributes = LabelTable(load_list(self.config.data_path, 'attributes.txt'), "attributes", self.ci)
		self.table_categories = LabelTable(load_list(self.config.data_path, 'categories.txt'), "categories", self.ci)
		self.table_colors = LabelTable(load_list(self.config.data_path, 'colors.txt'), "colors", self.ci)
		self.table_emotions = LabelTable(load_list(self.config.data_path, 'emotions.txt'), "emotions", self.ci)
		self.table_memes = LabelTable(load_list(self.config.data_path, 'memes.txt'), "memes", self.ci)
		self.table_nouns = LabelTable(load_list(self.config.data_path, 'nouns.txt'), "nouns", self.ci)
		self.table_people = LabelTable(load_list(self.config.data_path, 'people.txt'), "people", self.ci)
		self.table_popcultureadjectives = LabelTable(load_list(self.config.data_path, 'popcultureadjectives.txt'), "popcultureadjectives", self.ci)
		self.table_reactions = LabelTable(load_list(self.config.data_path, 'reactions.txt'), "reactions", self.ci)
		
		end_time = time.time()
		if not self.config.quiet:
			print(f"Loaded Ranking Tables in {end_time-start_time:.2f} seconds.")
		
		return
	
	def analyze_image(self, image: Image):
		image = image.convert('RGB')
		image_features = self.ci.image_to_features(image)
		
		top_attributes = self.table_attributes.rank(image_features, 2)
		top_categories = self.table_categories.rank(image_features, 4)
		top_color = self.table_colors.rank(image_features, 2)
		top_emotions = self.table_emotions.rank(image_features, 3)
		top_memes = self.table_memes.rank(image_features, 1)
		top_nouns = self.table_nouns.rank(image_features, 5)
		top_people = self.table_people.rank(image_features, 3)
		top_popcultureadjectives = self.table_popcultureadjectives.rank(image_features, 7)
		top_reactions = self.table_reactions.rank(image_features, 4)
		
		attributes_rank = {attribute: sim for attribute, sim in zip(top_attributes, self.ci.similarities(image_features, top_attributes))}
		category_ranks = {category: sim for category, sim in zip(top_categories, self.ci.similarities(image_features, top_categories))}
		color_ranks = {color: sim for color, sim in zip(top_color, self.ci.similarities(image_features, top_color))}
		emotions_ranks = {emotion: sim for emotion, sim in zip(top_emotions, self.ci.similarities(image_features, top_emotions))}
		meme_ranks = {meme: sim for meme, sim in zip(top_memes, self.ci.similarities(image_features, top_memes))}
		noun_ranks = {noun: sim for noun, sim in zip(top_nouns, self.ci.similarities(image_features, top_nouns))}
		people_ranks = {people: sim for people, sim in zip(top_people, self.ci.similarities(image_features, top_people))}
		popcultureadjective_ranks = {popcultureadjective: sim for popcultureadjective, sim in zip(top_popcultureadjectives, self.ci.similarities(image_features, top_popcultureadjectives))}
		reaction_ranks = {reaction: sim for reaction, sim in zip(top_reactions, self.ci.similarities(image_features, top_reactions))}
		
		weights = []
		weights.extend(attributes_rank.values())
		weights.extend(category_ranks.values())
		weights.extend(color_ranks.values())
		weights.extend(emotions_ranks.values())
		weights.extend(meme_ranks.values())
		weights.extend(noun_ranks.values())
		weights.extend(people_ranks.values())
		weights.extend(popcultureadjective_ranks.values())
		weights.extend(reaction_ranks.values())
		
		total = sum(weights)
		
		return { 
			#" Top Colors": top_color, 
			#" Top Attributes": top_attributes, 
			#" Top Emotions": top_emotions,  
			#" Top Categories": top_categories,  
			#" Top Memes": top_memes,  
			#" Top Nouns": top_nouns, 
			#" Top People": top_people, 
			#" Top Reactions": top_reactions, 
			#" Top Adjectives from pop-culture": top_popcultureadjectives, 
			#" Top Artists": top_artists, 
			#" Top Artistic Movements": top_movements, 
			"color_ranks": color_ranks, 
			"attributes_rank": attributes_rank, 
			"emotions_ranks": emotions_ranks, 
			"meme_ranks": meme_ranks, 
			"category_ranks": category_ranks, 
			"noun_ranks": noun_ranks, 
			"people_ranks": people_ranks, 
			"reaction_ranks": reaction_ranks, 
			"popcultureadjective_ranks": popcultureadjective_ranks,
		}
