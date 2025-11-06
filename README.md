ML-2025 Frontend + Logging package
=================================

Files generated:
- Pages/Index.cshtml                -> Chat UI (Razor)
- Pages/Index.cshtml.cs             -> PageModel that handles predictions and logging (OnPost, OnPostFeedback)
- Models/ChatLogRecord.cs           -> Chat record model
- Models/ChatMessage.cs             -> Message model (optional)
- Models/PredictionEngineHolder.cs  -> Holder for PredictionEngine DI (if you register it)
- Data/logs.json                    -> Stores all requests/responses (initially empty)
- Data/useful.json                  -> Stores only user-marked useful records (initially empty)
- Data/pergunta.csv                 -> Sample input CSV (you should replace this with your real file)
- expand_dataset.py                 -> Python script to expand pergunta.csv to N rows (default 3000)
- README.md                         -> This file

Instructions:
1. Copy the 'Pages' and 'Models' files into your Razor Pages project.
2. Ensure the Data folder exists at the project root. The code writes logs.json and useful.json to this folder.
3. If you already configure ML.NET PredictionEngine as a singleton/service, register it and pass into PredictionEngineHolder (or adjust IndexModel code).
4. To expand your dataset, run: `python expand_dataset.py 4000` (to generate 4000 rows) from project root.
5. The frontend sends POST /Index with JSON { inputText: '...' } and expects JSON { id, botText, prediction, probability }.
6. Feedback buttons call POST /Index?handler=Feedback with JSON { id, useful } to mark records as useful.

Notes:
- The logging code reads/writes full JSON arrays (simple approach). For high scale consider append-only logs or a DB.
- Replace the sample Data/pergunta.csv with your real file before running expand_dataset.py.
