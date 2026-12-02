All files could be found in directory "../Kostiantyn Kryvenko/Assigment2"

Components:
  - KK_TextScript This script is attached to TextManagerPro component, it gets the TMP component and keep it in a variable, in this script you can find ShowText(string message), EditPosition(float x, float y), ClearText(),ChangeSize(int size), and ChangeColor(Color color)
functions that allows to control the text and its properties
  - KK_TestText this is the script that attached to an empty game object called a TextDisplayManager this script is used to control the text by using functions from KK_TextScript, it clone the by pressing the return button it creates a clone of a text at the centre 
  of the scrip and when "space" button pressed it applies changes to this clone by using all functions from KK_TextScript with random value

  - "TextDisplay 1" prefab of the TMP object where is canvas is parent of TMP object itself
  - "TextDisplayManager" prefab of an empty game object with attached script for text managing

How to use:
1. Create an empty scene and drag the "TextDisplayManger" prefab in hierarchy
2. In "TextDisplayManger" inspector you will find a field saying "Text Clone Template". Drag "TextDisplay1" prefab into there.
3. Press play and after scene loaded press "Enter" you should see a red text saying a "New Text"
4. Press "Space" to see changes, you should see a random number from 0 to 9, with different size, position and blue color
