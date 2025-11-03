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
     * Complete the 'almostSorted' function below.
     *
     * The function accepts INTEGER_ARRAY arr as parameter.
     */
public static void almostSorted(List<int> arr)
{
    List<int> sorted = new List<int>(arr);
    sorted.Sort();
    int diff = 0;
    int[] inx = new int[2];

    for (int i = 0; i < arr.Count; i++){
        if (sorted[i] != arr[i]){
            diff++;
            if (diff <= 2)
                inx[diff - 1] = i + 1; // 1-based
        }
    }

    if (diff == 2){
        Console.WriteLine("yes");
        Console.WriteLine("swap " + inx[0] + " " + inx[1]);
    }else if (diff == 0){
        Console.WriteLine("yes");
    }else{
        for (int i = 0; i < arr.Count; i++){
            if (sorted[i] != arr[i]){
                inx[0] = i + 1; // 1-based
                break;
            }
        }
        for (int i = arr.Count - 1; i >= 0; i--){
            if (sorted[i] != arr[i]){
                inx[1] = i + 1; // 1-based
                break;
            }
        }

        var tmp = new List<int>(arr);
        int l = inx[0] - 1, r = inx[1] - 1;
        tmp.Reverse(l, r - l + 1);

        if (tmp.SequenceEqual(sorted)){
            Console.WriteLine("yes");
            Console.WriteLine("reverse " + inx[0] + " " + inx[1]);
        }
        else{
            Console.WriteLine("no");
        }
    }
}
}

class Solution
{
    public static void Main(string[] args)
    {
        int n = Convert.ToInt32(Console.ReadLine().Trim());

        List<int> arr = Console.ReadLine().TrimEnd().Split(' ').ToList().Select(arrTemp => Convert.ToInt32(arrTemp)).ToList();

        Result.almostSorted(arr);
    }
}
