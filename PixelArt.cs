using System.Collections.Generic;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace AgentPet;

static class PixelArt
{
    static readonly Dictionary<char,uint> Palette = new(){
        ['#']=0xFF251627,['b']=0xFF9B5543,['c']=0xFFEB8956,['d']=0xFFFFC066,
        ['w']=0xFFFFECC0,['g']=0xFF37825A,['l']=0xFF9ED953,['p']=0xFF634E86,
        ['a']=0xFF4AEDD2,['s']=0xFF323451,['r']=0xFFE8516A
    };
    public static BitmapSource Draw(string name){
        string[] lines=name switch {
            "玩具槌"=>[
                "   ##   ##      ","  #wr###wr#     "," #wrrr#rrr#     "," #rwr#rrrbr#    ",
                "##rr#rrrbrb#    ","#br#rrrbrb#     "," #brrrbrb##     ","  #brbrb#d#     ",
                "   ##bb#wdc#    ","     ## #wdc#   ","         #wdc#  ","          #wdc# ",
                "           #wdc#","            #dc#","             ## ","                "],
            "水槍"=>[
                "       #######  ","      #waaaaaa# ","      #aaaaaap# ","  ############  ",
                "##wdddwddddddd# ","#ppdddddddccccc#","#ppcccccccccccb#","##bbbbbbbbb#### ",
                "  #######c#dd#  ","       ####cd#  ","          #cd#  ","          #cc#  ",
                "          #cc#  ","           ##   ","                ","                "],
            "愛心"=>[
                "                ","                ","   ###    ###   ","  #www#  #rrr#  ",
                " #wwrrr##rrrrr# "," #wrrrrrrrrrrr# "," #rrrrrrrrrrrr# "," #rrrrrrrrrrrb# ",
                "  #rrrrrrrrrb#  ","   #rrrrrrrb#   ","    #rrrrrb#    ","     #rrrb#     ",
                "      #rb#      ","       ##       ","                ","                "],
            "盆栽"=>[
                "      ###       ","     #llg# ###  ","  ### #lg##ll#  "," #llg##gg#lg#   ",
                "##gllg#gggg##   ","#llgggg#gggll#  "," #ggglg#glggg#  ","   ###g#g###    ",
                "   ##########   ","   #wddddddc#   ","   #cccccccb#   ","   ##########   ",
                "    #dccbcb#    ","    #ccbcbb#    ","     #bbbb#     ","      ####      "],
            "桌燈"=>[
                "       ##       ","      #dd#      ","    ########    ","    #wddddd#    ",
                "   #wwdddddc#   ","   #wddddddc#   ","  #wdddddddcc#  ","  #ddddcccccb#  ",
                "  ####www#####  ","      #cc#      ","      #dc#      ","      #dc#      ",
                "     ##dc##     ","    #ddcccb#    ","   #bccbbbbc#   ","   ##########   "],
            "街機"=>[
                "  ############  ","  #pppppppppp#  ","  #rwwwwwwwrr#  ","  ############  ",
                "   #saaaaaas#   ","   #saasssas#   ","   #saasasss#   ","   #ssssssss#   ",
                "  ###c########  ","  #psbssrrddp#  ","  ############  ","   #pssssssp#   ",
                "   #pssdsssp#   ","   #pssssssp#   ","   #pppppppp#   ","   ##########   "],
            _=>[
                "        ##      ","       #dd# ##  ","      #dcc##bb# ","     #dcccccbb# ",
                "    #dccbbccc#  ","   #dccbbbbccc# ","  #dccbbwwbbcc# "," #dccbbbwbbbccc#",
                " ###bbbbbbbb### ","   #cwwccwwb#   ","   #cddccddb#   ","   #cccccccb#   ",
                "   #ccc##ccb#   ","   #cccsdccb#   ","   ##########   ","                "]
        };
        var pixels=new uint[256];
        for(int y=0;y<16;y++)for(int x=0;x<16;x++)
            pixels[y*16+x]=Palette.GetValueOrDefault(lines[y][x]);
        var pic=BitmapSource.Create(16,16,96,96,PixelFormats.Bgra32,null,pixels,64);
        pic.Freeze();return pic;
    }
}
