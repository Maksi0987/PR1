using System;
using System.Collections.Generic;
using System.Text;

namespace CW1.Models
{
    public class Block
    {
        public int Index { get; set; }
        public DateTime TimeStep { get; set; }
        public string Author { get; set; }
        public string Data { get; set; }
        public string PreviousHash { get; set; }
        public string Hash { get; set; }
        public int Nonce { get; set; }
        public Block(int index, DateTime timeStep, string author, string data, string previousHash)
        {
            Index = index;
            TimeStep = timeStep;
            Author = author;
            Data = data;
            PreviousHash = previousHash;
            Hash = string.Empty;
        }
    }
}
