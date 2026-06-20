// This page carries the question and the user's input to the chatbot

namespace Final_Laricy.Models
{
    public class ChatRequest
    {
        public string Question { get; set; }

        public string BaseMachine { get; set; }
        public string CPU { get; set; }
        public int RAM { get; set; }
        public bool WindowsPro { get; set; }
        public bool LEDLighting { get; set; }
        public bool LiquidCooling { get; set; }
    }
}
