using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization;
using System.Text.RegularExpressions;
using System.Text;
using System;

class Result
{

    /*
     * Complete the 'timeInWords' function below.
     *
     * The function is expected to return a STRING.
     * The function accepts following parameters:
     *  1. INTEGER h
     *  2. INTEGER m
     */

    public static string timeInWords(int h, int m)
    {
        List <string> hours = new List<string> {"one","two","three","four","five","six","seven","eight","nine","ten","eleven","twelve"};
        List <string> minutes = new List<string> { "o'clock","one","two","three","four","five","six","seven","eight","nine","ten",
        "eleven","twelve","thirteen","fourteen","quarter","sixteen", "seventeen", "eighteen", "nineteen","twenty","twenty one","twenty two",
        "twenty three","twenty four","twenty five","twenty six","twenty seven","twenty eight","twenty nine","half"};

        string word="";

        if(m==0){
            word = hours[h-1] + " ";
            word+=minutes[m];
        }
        else if(m<=30){
            word = minutes[m]+ " ";
            if(m==1){
                word += "minute ";
            }
            else if(m!=15 && m != 30){
                word += "minutes ";
            }
            word += "past ";
            word += hours[h-1];
        }
        else{
            int temp = 60 -m;
            word = minutes[temp]+ " ";
            if(temp==1){
                word += "minute ";
            }
            else if(temp!=15 && temp != 30){
                word += "minutes ";
            }
            word += "to ";
            word += hours[(h%12)];
        }
        return word;

    }

}

class Solution
{
    public static void Main(string[] args)
    {
        TextWriter textWriter = new StreamWriter(@System.Environment.GetEnvironmentVariable("OUTPUT_PATH"), true);

        int h = Convert.ToInt32(Console.ReadLine().Trim());

        int m = Convert.ToInt32(Console.ReadLine().Trim());

        string result = Result.timeInWords(h, m);

        textWriter.WriteLine(result);

        textWriter.Flush();
        textWriter.Close();
    }
}
