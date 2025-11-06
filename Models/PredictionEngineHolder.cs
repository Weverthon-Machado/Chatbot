using Microsoft.ML;

namespace ML_2025.Models
{
    public class PredictionEngineHolder
    {
        public PredictionEngine<SentimentData, SentimentPrediction> Engine { get; set; }
        public bool EngineAvailable => Engine != null;
        public PredictionEngineHolder(PredictionEngine<SentimentData, SentimentPrediction> engine)
        {
            Engine = engine;
        }
    }
}
