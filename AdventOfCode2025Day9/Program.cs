using AdventOfCode2025Day9;
using System.Buffers;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Xml;

void FloodFill(bool[][] image, int sr, int sc, bool value)
{
    bool original = image[sr][sc];
    if (original == value)
    {
        return;
    }

    Stack<Tile> tiles = new Stack<Tile>();

    tiles.Push(new Tile(sc, sr));
    while (tiles.Count != 0)
    {
        Tile temp = tiles.Pop();
        int y1 = temp.Y;
        while (y1 >= 0 && image[y1][temp.X] == original)
        {
            y1--;
        }
        y1++;
        bool spanLeft = false;
        bool spanRight = false;

        while (y1 < image.Length && image[y1][temp.X] == original)
        {
            image[y1][temp.X] = true;
            if (!spanLeft && temp.X > 0 && image[y1][temp.X - 1] == original)
            {
                tiles.Push(new Tile(temp.X - 1, y1));
                spanLeft = true;
            }
            else if (spanLeft && temp.X - 1 == 0 && image[y1][temp.X + 1] != original)
            {
                spanLeft = false;
            }
            if (!spanRight && temp.X < image[y1].Length - 1 && image[y1][temp.X + 1] == original)
            {
                tiles.Push(new Tile(temp.X + 1, y1));
                spanRight = true;
            }
            else if (spanRight && temp.X < image[y1].Length - 1 && image[y1][temp.X + 1] != original)
            {
                spanRight = true;
            }
            y1++;
        }
    }
    // image[sr][sc] = value;
    // if (sr != 0)
    // {
    //     if (image[sr - 1][sc] == original)
    //     {
    //         FloodFill(image, sr - 1, sc, value);
    //     }
    // }
    // if (sr != image.Length - 1)
    // {
    //     if (image[sr + 1][sc] == original)
    //     {
    //         FloodFill(image, sr + 1, sc, value);
    //     }
    // }
    // if (sc != 0)
    // {
    //     if (image[sr][sc - 1] == original)
    //     {
    //         FloodFill(image, sr, sc - 1, value);
    //     }
    // }
    // if (sc != image[sr].Length - 1)
    // {
    //     if (image[sr][sc + 1] == original)
    //     {
    //         FloodFill(image, sr, sc + 1, value);
    //     }
    // }
}

// List<string> input = new List<string>() { "7,1", "11,1", "11,7", "9,7", "9,5", "2,5", "2,3", "7,3" };
List<string> input = new List<string>() { "98149,50096", "98149,51320", "98283,51320", "98283,52552", "98418,52552", "98418,53717", "97561,53717", "97561,54916", "97402,54916", "97402,56191", "97852,56191", "97852,57374", "97504,57374", "97504,58479", "96769,58479", "96769,59792", "97171,59792", "97171,60938", "96714,60938", "96714,62177", "96649,62177", "96649,63356", "96328,63356", "96328,64508", "95920,64508", "95920,65463", "94945,65463", "94945,66631", "94632,66631", "94632,67713", "94088,67713", "94088,69039", "94123,69039", "94123,70099", "93515,70099", "93515,71061", "92720,71061", "92720,72524", "92910,72524", "92910,73136", "91489,73136", "91489,74419", "91293,74419", "91293,75648", "90966,75648", "90966,76623", "90221,76623", "90221,77323", "89089,77323", "89089,78420", "88541,78420", "88541,79539", "88005,79539", "88005,80155", "86832,80155", "86832,81503", "86549,81503", "86549,82398", "85716,82398", "85716,82997", "84574,82997", "84574,84354", "84217,84354", "84217,84671", "82826,84671", "82826,85481", "81928,85481", "81928,86391", "81114,86391", "81114,87480", "80436,87480", "80436,88103", "79372,88103", "79372,89046", "78552,89046", "78552,89441", "77335,89441", "77335,89838", "76141,89838", "76141,90654", "75227,90654", "75227,91365", "74239,91365", "74239,92081", "73247,92081", "73247,92782", "72239,92782", "72239,93026", "70998,93026", "70998,93413", "69842,93413", "69842,94169", "68850,94169", "68850,94753", "67772,94753", "67772,94968", "66552,94968", "66552,95166", "65337,95166", "65337,96281", "64419,96281", "64419,96109", "63094,96109", "63094,96659", "61981,96659", "61981,96466", "60685,96466", "60685,96669", "59493,96669", "59493,97420", "58401,97420", "58401,97047", "57111,97047", "57111,98113", "56029,98113", "56029,97715", "54755,97715", "54755,97760", "53541,97760", "53541,97640", "52320,97640", "52320,98082", "51122,98082", "51122,98415", "49903,98415", "49903,97492", "48701,97492", "48701,98259", "47455,98259", "47455,97501", "46287,97501", "46287,97603", "45063,97603", "45063,97948", "43795,97948", "43795,97422", "42638,97422", "42638,96938", "41490,96938", "41490,96859", "40272,96859", "40272,96275", "39163,96275", "39163,96615", "37830,96615", "37830,95679", "36830,95679", "36830,95815", "35524,95815", "35524,95641", "34297,95641", "34297,94734", "33330,94734", "33330,94188", "32246,94188", "32246,93771", "31112,93771", "31112,93562", "29878,93562", "29878,92941", "28829,92941", "28829,92633", "27621,92633", "27621,92127", "26507,92127", "26507,90926", "25797,90926", "25797,91063", "24291,91063", "24291,89724", "23705,89724", "23705,89668", "22272,89668", "22272,88546", "21576,88546", "21576,88024", "20445,88024", "20445,87398", "19380,87398", "19380,86115", "18869,86115", "18869,85268", "18007,85268", "18007,84643", "16936,84643", "16936,83906", "15957,83906", "15957,82842", "15310,82842", "15310,82330", "14071,82330", "14071,80937", "13816,80937", "13816,80518", "12418,80518", "12418,79314", "11971,79314", "11971,78448", "11096,78448", "11096,77441", "10404,77441", "10404,76510", "9599,76510", "9599,75048", "9633,75048", "9633,74084", "8898,74084", "8898,73037", "8297,73037", "8297,71955", "7763,71955", "7763,71218", "6522,71218", "6522,69800", "6678,69800", "6678,68987", "5508,68987", "5508,67570", "5755,67570", "5755,66636", "4802,66636", "4802,65333", "4844,65333", "4844,64195", "4435,64195", "4435,63235", "3393,63235", "3393,61931", "3537,61931", "3537,60707", "3437,60707", "3437,59485", "3372,59485", "3372,58325", "3010,58325", "3010,57128", "2838,57128", "2838,55962", "2421,55962", "2421,54802", "1820,54802", "1820,53521", "2508,53521", "2508,52311", "2539,52311", "2539,51115", "2219,51115", "2219,50089", "94539,50089", "94539,48701", "2499,48701", "2499,47465", "1920,47465", "1920,46251", "2036,46251", "2036,45011", "1902,45011", "1902,43822", "2259,43822", "2259,42693", "2933,42693", "2933,41483", "3024,41483", "3024,40315", "3347,40315", "3347,39095", "3432,39095", "3432,37844", "3437,37844", "3437,36624", "3606,36624", "3606,35415", "3840,35415", "3840,34519", "5004,34519", "5004,33174", "4846,33174", "4846,32153", "5579,32153", "5579,31033", "6045,31033", "6045,29764", "6189,29764", "6189,28954", "7311,28954", "7311,27722", "7558,27722", "7558,26834", "8459,26834", "8459,25657", "8836,25657", "8836,24362", "9050,24362", "9050,23308", "9676,23308", "9676,22505", "10665,22505", "10665,21542", "11408,21542", "11408,20615", "12195,20615", "12195,19321", "12528,19321", "12528,18910", "13931,18910", "13931,18053", "14782,18053", "14782,16947", "15368,16947", "15368,15986", "16122,15986", "16122,15275", "17123,15275", "17123,14036", "17638,14036", "17638,13749", "19005,13749", "19005,12493", "19542,12493", "19542,11719", "20490,11719", "20490,11063", "21528,11063", "21528,10484", "22613,10484", "22613,9632", "23511,9632", "23511,9231", "24702,9231", "24702,8969", "25957,8969", "25957,7711", "26638,7711", "26638,7493", "27904,7493", "27904,6884", "28957,6884", "28957,6354", "30051,6354", "30051,5683", "31086,5683", "31086,5537", "32342,5537", "32342,4632", "33300,4632", "33300,4368", "34504,4368", "34504,4004", "35669,4004", "35669,3899", "36908,3899", "36908,3887", "38158,3887", "38158,2838", "39155,2838", "39155,2664", "40370,2664", "40370,2502", "41585,2502", "41585,2442", "42811,2442", "42811,2202", "44009,2202", "44009,1773", "45193,1773", "45193,1779", "46424,1779", "46424,2113", "47667,2113", "47667,2461", "48890,2461", "48890,1879", "50096,1879", "50096,2150", "51308,2150", "51308,2067", "52526,2067", "52526,2162", "53739,2162", "53739,2567", "54919,2567", "54919,2277", "56174,2277", "56174,2732", "57337,2732", "57337,2982", "58524,2982", "58524,2825", "59792,2825", "59792,3597", "60865,3597", "60865,3656", "62098,3656", "62098,4231", "63195,4231", "63195,3956", "64547,3956", "64547,4822", "65543,4822", "65543,5323", "66648,5323", "66648,5708", "67794,5708", "67794,6332", "68842,6332", "68842,6545", "70071,6545", "70071,7095", "71152,7095", "71152,7819", "72140,7819", "72140,8090", "73371,8090", "73371,8558", "74506,8558", "74506,9355", "75446,9355", "75446,9575", "76758,9575", "76758,10546", "77577,10546", "77577,11065", "78709,11065", "78709,12226", "79360,12226", "79360,13026", "80271,13026", "80271,13333", "81605,13333", "81605,14454", "82243,14454", "82243,15429", "82993,15429", "82993,16448", "83686,16448", "83686,16730", "85140,16730", "85140,17580", "86027,17580", "86027,18788", "86504,18788", "86504,19587", "87450,19587", "87450,20649", "88074,20649", "88074,21621", "88808,21621", "88808,22620", "89504,22620", "89504,23897", "89778,23897", "89778,24528", "91047,24528", "91047,25567", "91695,25567", "91695,26551", "92445,26551", "92445,27672", "92953,27672", "92953,29003", "93020,29003", "93020,29887", "94005,29887", "94005,31018", "94478,31018", "94478,32106", "95057,32106", "95057,33388", "95127,33388", "95127,34671", "95140,34671", "95140,35702", "95891,35702", "95891,36936", "96002,36936", "96002,38053", "96524,38053", "96524,39176", "97068,39176", "97068,40340", "97484,40340", "97484,41668", "97025,41668", "97025,42848", "97316,42848", "97316,44004", "97834,44004", "97834,45193", "98224,45193", "98224,46461", "97726,46461", "97726,47670", "97819,47670", "97819,48871", "98356,48871", "98356,50096" };
// List<string> input = new List<string>() {"1,1", "3,1", "3,3", "5,3", "5,1", "7,1", "7,9", "5,9", "5,7", "3,7", "3,9", "1,9"};

List<Tile> tiles = new();
foreach (string coord in input)
{
    string[] parts = coord.Split(',');
    tiles.Add(new Tile(Int32.Parse(parts[0]), Int32.Parse(parts[1])));
}

Tile largestX = tiles.OrderByDescending(t => t.X).FirstOrDefault();
Tile largestY = tiles.OrderByDescending(t => t.Y).FirstOrDefault();


bool[][] floor = new bool[largestY.Y + 1][];
for(long i = 0; i <= largestY.Y; i++)
{
    //Console.WriteLine($"Adding row {i}");
    //floor.Add(Enumerable.Repeat('.', largestX.X + 1).ToList());
    floor[i] = Enumerable.Repeat(false, largestX.X + 1).ToArray();
}

Tile previous = null;
Console.WriteLine("Before updates");
foreach (Tile tile in tiles)
{
    if (previous == null)
    {
        floor[tile.Y][tile.X] = true;
    }
    else
    {
        if (tile.X == previous.X)
        {
            if (tile.Y > previous.Y)
            {
                for (int i = previous.Y; i <= tile.Y; i++)
                {
                    floor[i][tile.X] = true;
                }
            }
            else
            {
                for (int i = tile.Y; i <= previous.Y; i++)
                {
                    floor[i][tile.X] = true;
                }
            }
        }
        else
        {
            if (tile.X > previous.X)
            {
                for (int i = previous.X; i <= tile.X; i++)
                {
                    floor[tile.Y][i] = true;
                }
            }
            else
            {
                for(int i = tile.X; i <= previous.X; i++)
                {
                    floor[tile.Y][i] = true;
                }
            }
        }
    }
    previous = tile;
}

Tile firstTile = tiles[0];
if (firstTile.X == previous.X)
{
    if (firstTile.Y > previous.Y)
    {
        for (int i = previous.Y; i <= firstTile.Y; i++)
        {
            floor[i][firstTile.X] = true;
        }
    }
    else
    {
        for (int i = firstTile.Y; i <= previous.Y; i++)
        {
            floor[i][firstTile.X] = true;
        }
    }
}
else
{
    if (firstTile.X > previous.X)
    {
        for (int i = previous.X; i <= firstTile.X; i++)
        {
            floor[firstTile.Y][i] = true;
        }
    }
    else
    {
        for (int i = firstTile.X; i <= previous.X; i++)
        {
            floor[firstTile.Y][i] = true;
        }
    }
}

int[] indexesOfLargestX = [];
for (int i = 0; i < tiles.Count; i++)
{
    if (tiles[i].X == largestX.X)
        indexesOfLargestX = indexesOfLargestX.Append(i).ToArray();
}

int previousIndex = indexesOfLargestX[0];
int currentIndex = indexesOfLargestX[1];
if (previousIndex != currentIndex - 1)
    for (int i = 0; i <= indexesOfLargestX.Length; i++)
    {
        if (previousIndex == indexesOfLargestX[i])
            continue;
        if (previousIndex == currentIndex - 1)
            break;
        if (currentIndex == indexesOfLargestX.Last())
            previousIndex = indexesOfLargestX[0];
        previousIndex = currentIndex;
        currentIndex = indexesOfLargestX[i + 1];
    }

int startY = 0;
int startX = 0;

if (tiles[previousIndex].Y > tiles[currentIndex].Y)
{
    startY = tiles[currentIndex].Y + 1;
    startX = tiles[currentIndex].X - 1;
}
else
{
    startY = tiles[previousIndex].Y + 1;
    startX = tiles[previousIndex].X - 1;
}
//bool temp = floor[startX][startY];
FloodFill(floor, startY, startX, true);

string fileName = "output.txt";
// if (File.Exists(fileName))
//     File.Delete(fileName);
// File.Create(fileName);
using (StreamWriter sw = new StreamWriter(fileName, true))
    foreach (var y in floor)
    {
        string line = "";
        foreach (var x in y)
        {
            // Console.Write(x ? 'X' : '.');
            line += x ? 'X' : '.';
        }
        Console.WriteLine(line);
        // sw.WriteLine($"{line}");
    }
Console.WriteLine("After fill");
List<Tile> orderedTiles = tiles.OrderBy(t => t.X).ToList();

long largestArea = 0;

for (int i = 0; i < orderedTiles.Count; i++)
{
    Tile a = orderedTiles[i];
    for (int j = i + 1; j < orderedTiles.Count; j++)
    {
        Tile b = orderedTiles[j];
        bool contiguous = true;
        // left & right side
        int smallY = a.Y < b.Y ? a.Y : b.Y;
        int bigY = a.Y > b.Y ? a.Y : b.Y;
        for (int y = smallY; y <= bigY; y++)
        {
            if (!floor[y][a.X])
            {
                contiguous = false;
                break;
            }
            if (!floor[y][b.X])
            {
                contiguous = false;
                break;
            }
        }
        if (!contiguous)
            continue;
        
        for (int x = a.X; x <= b.X; x++)
        {
            if (!floor[b.Y][x])
            {
                contiguous = false;
                break;
            }
            if (!floor[a.Y][x])
            {
                contiguous = false;
                break;
            }
        }
        if (!contiguous)
            continue;
        long w = Math.Abs(orderedTiles[i].X - orderedTiles[j].X) + 1;
        long h = Math.Abs(orderedTiles[i].Y - orderedTiles[j].Y) + 1;
        long area = w * h;
        if (area > largestArea)
            largestArea = area;
    }
}

Console.WriteLine(largestArea);
//List<Tile> orderedTiles = tiles.OrderBy(t => t.X).ToList();

//long largestArea = 0;

//for (int i = 0; i < orderedTiles.Count; i++)
//{
//    for (int j = i + 1; j < orderedTiles.Count; j++)
//    {
//        long w = Math.Abs(orderedTiles[i].X - orderedTiles[j].X) + 1;
//        long h = Math.Abs(orderedTiles[i].Y - orderedTiles[j].Y) + 1;
//        long area = w * h;
//        if (area > largestArea)
//            largestArea = area;
//    }
//}

//Console.WriteLine(largestArea);