=============================================================
  पंचांग Excel Macro (.xlsm) + Python किट — उपयोग विधि
=============================================================

इस फ़ोल्डर में आपकी Excel .xlsm फ़ाइल बनाने के लिए सब कुछ शामिल है:
  1. Create_Panchang_XLSM.bat  -> इस पर Double-Click करें (1-क्लिक सेटअप)
  2. pcore.py, engine.py, build.py -> लाहिरी पंचांग गणना Python कोड (9 शीट्स)
  3. Panchang_Macro.bas        -> Excel VBA मैक्रो (बटन क्लिक पर Python चलाएगा)
  4. make_template.py / make_xlsm.ps1 -> .xlsm व बैंगनी बटन बनाने वाली स्क्रिप्ट

कैसे चलाएँ (सिर्फ 3 कदम):
  कदम 1: इस ZIP फ़ाइल को किसी नए फ़ोल्डर में Extract करें (जैसे Desktop\Panchang)।
  कदम 2: "Create_Panchang_XLSM.bat" पर Double-Click करें।
         -> यह अपने आप "Panchang_App.xlsm" (पीले डेटा एंट्री खानों और
            बैंगनी "▶ गणना करें" बटन के साथ) बना देगा और Excel में खोल देगा।
  कदम 3: Excel में ऊपर "Enable Content / Enable Macros" पर क्लिक करें।
         पीले खानों में स्थान, अक्षांश, देशांतर और तिथियाँ बदलें और
         "▶ गणना करें" बटन दबाएँ -> नीचे सभी 9 पंचांग शीट्स बन जाएँगी!

नोट: यदि पहली बार Excel में VBA Auto-Import बंद हो (Trust Center setting):
  - Excel में Alt + F11 दबाएँ
  - File -> Import File -> Panchang_Macro.bas चुनें
  - Ctrl + S से सेव करें और VBA विंडो बंद कर दें।
  इसके बाद बटन हर बार 1 क्लिक में काम करेगा!
