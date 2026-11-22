import os
import sys
from PIL import Image
from pathlib import Path
from image_analysis import ImageAnalysis

class MemeAnalyzer():
	def __init__(self, clip_model_name: str="ViT-L-14/openai", caption_model_name: str="blip-large", clip_interrogator_path: str="..\\Lib\\site-packages\\clip_interrogator"):
	
		# <clip_model_name> <caption_model_name> <clip_interrogator_path>
		
		# Parameters
		self.clip_model_name = clip_model_name
		self.caption_model_name = caption_model_name
		self.clip_interrogator_path = clip_interrogator_path
		self.data_path = os.path.join(self.clip_interrogator_path , 'data')
		self.image_extensions = ["*.png", "*.jpg", "*.jpeg", "*.gif", "*.bmp", "*.tiff"]
		
		# Set the working directory
		os.chdir(self.clip_interrogator_path)
		
		# Set module import path 
		sys.path.append(self.clip_interrogator_path)
		
		print(f'Initializing ImageAnalysis...')
		self.ia = ImageAnalysis(self.device, self.clip_model_name, self.caption_model_name, self.data_path)
		
		return
	
	def analyze_one(self, image_path: str):
		image = Image.open(image_path)
		results = self.ia.analyze_image(image)
		return results
	
	def is_blank(self, s):
		return s in (None, '') or not s.strip()
