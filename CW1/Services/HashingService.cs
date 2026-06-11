using CW1.Models;
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace CW1.Services
{
    public class HashingService
    {
        public string ComputeHash(Block block)
        {
            string blockData = $"{block.Index}{block.TimeStep}{block.Data}{block.PreviousHash}{block.Nonce}";
            return ComputeHash(blockData);
        }
        private string ComputeHash(string input)
        {
            byte[] inputBytes = Encoding.UTF8.GetBytes(input);
            byte[] hashBytes = SHA256.HashData(inputBytes);
            return Convert.ToHexString(hashBytes);
        }
    }
}
