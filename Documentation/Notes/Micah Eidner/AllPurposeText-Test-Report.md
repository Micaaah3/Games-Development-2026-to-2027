# All Purpose bar test report

## Method
  I created a custom editor class called ME_TextTester that overrides the original script's inspector gui to add buttons.
  
  <img width="450" height="196" alt="image" src="https://github.com/user-attachments/assets/c2bdad25-26d8-4cbf-90f6-6d98f506ecf5" />
  
  The buttons tested the different functions, which can be found below.

  I have created the functions RandomString and RandomColor.
  
  RandomString works by generating a string of a random value in between minCharAmount and maxCharAmount, and chooses from a long list of symbols, alphanumeric + symbols, and adds that to a string builder.
  
  RandomColor works by randomly generating 3 float between 0 and 255, then divides that number by 255, converts it to a color and then returns. 

## Notes

There was no way to change the width and height of the text box, which caused it to overflow. See below. Everything else worked.

<img width="260" height="134" alt="image" src="https://github.com/user-attachments/assets/753813e2-42f5-4f17-8a0e-ee4265755b7a" />

## Tested Functions:
- [x] ChangeSize
- [x] ShowText
- [x] ClearText
- [x] ChangeColor
- [x] EditPosition
