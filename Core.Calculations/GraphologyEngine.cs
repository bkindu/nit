using System;
using System.Collections.Generic;
using static Core.Calculations.VbCompat;

namespace Core.Calculations
{
    public sealed class GraphologyInput
    {
        public string NativeName { get; set; } = string.Empty;
        public string Margins { get; set; } = string.Empty;
        public string Size { get; set; } = string.Empty;
        public string Slant { get; set; } = string.Empty;
        public string Regularity { get; set; } = string.Empty;
        public string Legibility { get; set; } = string.Empty;
        public string Pressure { get; set; } = string.Empty;
        public string Zones { get; set; } = string.Empty;
        public string ZoneDominating { get; set; } = string.Empty;
        public string Lines { get; set; } = string.Empty;
        public string LineDirection { get; set; } = string.Empty;
        public string LinesSpace { get; set; } = string.Empty;
        public string WidthWords { get; set; } = string.Empty;
        public string TerminalOfWords { get; set; } = string.Empty;
        public string ThinThickWords { get; set; } = string.Empty;
        public string WidthOfLetters { get; set; } = string.Empty;
        public string JoiningLetters { get; set; } = string.Empty;
        public string FormsOfLetters { get; set; } = string.Empty;
        public string TypeOfLoops { get; set; } = string.Empty;
        public string LoopUpper { get; set; } = string.Empty;
        public string LowerLoop { get; set; } = string.Empty;
        public string Signatures { get; set; } = string.Empty;
    }

    public static class GraphologyOptions
    {
        public static readonly string[] Margins =
        {
            "Left margin very small or no left margin",
            "Left margin very wide",
            "Left margin increasing step by step per line",
            "Left margin decreasing step by step per line",
            "Left margin uneven and untidy",
            "Right margin very small or no right margin",
            "Right margin very wide",
            "Upper margin wide",
            "Upper margin narrow",
            "All margins normal",
            "All margins narrow",
            "All margins wide",
            "All margins like a picture frame"
        };

        public static readonly string[] Size = { "Large size", "Small size", "Medium size" };

        public static readonly string[] Slant =
        {
            "Left slant of writing",
            "Right slant of writing",
            "Varying slant of writing",
            "Vertical or upright slant of writing",
            "Exaggerated (Abnormal) left or right slant of writing"
        };

        public static readonly string[] Regularity = { "Regular pattern", "Irregular pattern" };

        public static readonly string[] Legibility =
        {
            "Plain writing (without flourishes & legible)",
            "Illegible but neat",
            "Illegible and untidy",
            "Uselss flourishes"
        };

        public static readonly string[] Pressure = { "Heavy Pressure while Writing", "Light Pressure while Writing" };

        public static readonly string[] Zones =
        {
            "1.Upper, Middle & Lower - all zones Equal",
            "2.Upper Large, Middle & Lower Small",
            "3.Upper Large, Middle Small & Lower Large",
            "4.Upper Small, Middle Average & Lower Large",
            "5.Upper Small, Middle Large & Lower Large",
            "6.Upper Large, Middle Large & Lower Small",
            "7.Upper Small, Middle Large & Lower Small"
        };

        public static readonly string[] ZoneDominating =
            { "1.Dominating Upper Zone", "2.Dominating Middle Zone", "3.Dominating Lower Zone" };

        public static readonly string[] Lines =
        {
            "1.Text increasing as we read on (beginning-end)",
            "2.Text decreasing as we read on (beginning-end)",
            "3.Text equal in size in a line (beginning to end)"
        };

        public static readonly string[] LineDirection =
        {
            "1.Downward slope of lines",
            "2.Upward slope of lines",
            "3.Concave lines",
            "4.Convex lines",
            "5.Horizontal lines"
        };

        public static readonly string[] LinesSpace =
        {
            "1.Wide space between the lines",
            "2.Narrow space between the lines",
            "3.Well/Equal space between the lines",
            "4.Unequal space between the lines"
        };

        public static readonly string[] WidthWords = { "Wide word spacing", "Narrow word spacing" };

        public static readonly string[] TerminalOfWords =
        {
            "Ascending terminal of words",
            "Descending terminal of words",
            "Horizontal (without hook) terminal of words",
            "Horizontal (with hook) terminal of words",
            "Short (Narrower) terminal of words",
            "Enlarged terminal of words",
            "Heavy pressure on terminal of words",
            "Ending of words with curved line",
            "Graceful ending of words",
            "Terminal of words turning back"
        };

        public static readonly string[] ThinThickWords =
        {
            "Thin strokes (clearly marked - threaded are illegible)",
            "Thick strokes (brush like)",
            "Threadlike writing (strokes)"
        };

        public static readonly string[] WidthOfLetters =
            { "Narrow width between letters", "Broad width between letters", "Normal width between letters" };

        public static readonly string[] JoiningLetters =
        {
            "Disconnected letters",
            "Connected letters",
            "Gap between 1st & following letters",
            "Gaps with regularity after every 3-4 letters"
        };

        public static readonly string[] FormsOfLetters =
            { "Angular form of letters", "Arcades form of letters", "Garlands form of letters", "Round form of letters" };

        public static readonly string[] TypeOfLoops =
            { "Compressed lower part of loop", "Inflated lower part of loop" };

        public static readonly string[] LoopUpper =
        {
            "Inflated loops above the line",
            "High upper loops (as in k, h, l)",
            "Compressed upper loops (as in k, h, l)",
            "Elimination of initial stroke on the loop",
            "Broken upper loop"
        };

        public static readonly string[] LowerLoop =
        {
            "Inflated lower loops",
            "No lower loops",
            "Short ineffectual lower loops",
            "Angular lower loops",
            "Rightward turn on a down stroke",
            "Double loop in the lower part",
            "Return stroke to the left on the lower part",
            "Broken lower loops",
            "Whorl type incurve on the stem"
        };

        public static readonly string[] Signatures =
        {
            "1.Absence of any fluorishes",
            "2.Underlining, downward slanting strokes, not joined to the name",
            "3.Underlining, straight/curved stroke, joined to the name",
            "4.Underlining, straight/curved stroke not joined to the name",
            "5.Underlining a stroke which curves back horizontally",
            "6.Underlining a curved 'cock screw' flourish",
            "7.Underlining wavy or curly somewhat horizontal line",
            "8.Underlining or followed by a knotted lasso",
            "9.Followed by a curved upward stroke",
            "10.Followed by an almost vertical line",
            "11.Followed by a downward stroke of more than 1 curve",
            "12.Followed by a dog",
            "13.Followed by a hooked line",
            "14.Followed by an angular backstroke",
            "15.Covered with a surrounding stroke (oval like coverage)",
            "16.Covered with many surrounding strokes (oval like coverage)",
            "17.Covered with a curved and complicated flourish",
            "18.Showing signs of retracing (overwriting/cutting)",
            "19.Size larger than ordinary writing",
            "20.Size smaller than ordinary writing"
        };
    }

    /// <summary>
    /// Port of Graphology.vb (all 21 handwriting categories + verbatim paragraphs).
    /// </summary>
    public static class GraphologyEngine
    {
        public static string BuildReport(AstroContext ctx, GraphologyInput input)
        {
            if (ctx == null) throw new ArgumentNullException(nameof(ctx));
            if (input == null) throw new ArgumentNullException(nameof(input));

            const int iLM = 10;
            ctx.iLM = iLM;
            ctx.Tx = string.Empty;
            string name = string.IsNullOrWhiteSpace(input.NativeName) ? ctx.sNativeName : input.NativeName;

            string title = "GRAPHOLOGY READING OF " + (name ?? string.Empty).ToUpperInvariant();
            ctx.tt(Space(Math.Max(0, 40 - title.Length / 2)) + title);
            ctx.tt(string.Empty);

            void p(string s) => ctx.tt(Space(iLM) + s);

            p("    Graphology is  the  study   of   a   person's  character  and");
            p("accomplishments through the medium of his (we refer to the writer");
            p("as `he', may it be `she',  for  the  sake  of  convenience) hand-");
            p("writing.  It is worthwhile  mentioning  that this science can not");
            p("foretell about the future. Today Graphology is universally recog-");
            p("nized by the medical and legal professions. No matter how you are");
            p("taught to write at school, your handwriting will eventually  take");
            p("on your own personal  style  and  become a unique  guide to  your");
            p("character.If the specimen of writing produced to the Graphologist");
            p("for analysis is not written in natural style, it may lead to some");
            p("confusions to the analyst. I have analysed hundreds of anonymous");
            p("letters as well as writings and prepared some amazing analyses by");
            p("the grace of God.");
            p(StrDup(65, '-'));
            p("A: WRITING IN GENERAL");
            p("(i) Margins on paper while writing");

            // 1. Margins
            switch (input.Margins)
            {
                case "Left margin very small or no left margin":
                    p("LEFT MARGIN VERY SMALL OR NO LEFT MARGIN");
                    p("    You are like  the swimmer  who clings to the  edge  of the");
                    p("pool being too much cautious. You lack self-confidence in initiat-");
                    p("ing new ventures. Either  you are  clinging to the past or you are");
                    p("much calculative and economical, refusing to make a grand entrance.");
                    break;
                case "Left margin very wide":
                    p("LEFT MARGIN VERY WIDE");
                    p("    The writer may have a need to demonstrate that he has cut");
                    p("himself off from his background and can be successful on his own.");
                    break;
                case "Left margin increasing step by step per line":
                    p("LEFT MARGIN INCREASING STEP BY STEP PER LINE");
                    p("    You are more interested in  the  thoughts  being expressed");
                    p("than in the looks of the people - your aesthetic  sense  overpower");
                    p("your caution.  Also a  sign  of  extravagance.  You may save money");
                    p("for necessities yet  spent it on some beautiful object that satis-");
                    p("fied you  aesthetically.  The overriding desire here is to possess");
                    p("something of   beauty   rather  than something of practical value.");
                    p("Generosity will often overcome your desire to be sensible.You seem");
                    p("to spend instinctively- and this includes energy as well as money.");
                    break;
                case "Left margin decreasing step by step per line":
                    p("LEFT MARGIN DECREASING STEP BY STEP PER LINE");
                    p("    There is evidence  of  the sense of economy overcoming the");
                    p("aestheticism in your  nature.  You may desire to surround yourself");
                    p("with objects of beauty,and you do so momentarily but very soon you");
                    p("begin to feel the  necessity  to  make  up for your lavishness and");
                    p("economize in other things. Generally  experience  teach  you to be");
                    p("thrifty, no matter how much money you might have. Consequently you");
                    p("compromise by spending on some things and economizing on others.");
                    break;
                case "Left margin uneven and untidy":
                    p("LEFT MARGIN UNEVEN AND UNTIDY");
                    p("    You are inconsistent  and not always concerned  with keep-");
                    p("ing order around you.  You have a rationale  about  spending money");
                    p("or energy and is often referred to as mixed up.");
                    break;
                case "Right margin very small or no right margin":
                    p("RIGHT MARGIN VERY SMALL OR NO RIGHT MARGIN");
                    p("    You can not ignore your surroundings and very much invol-");
                    p("ved with everyone and everything around you. You have no fears of");
                    p("the future and meets it head-on.");
                    break;
                case "Right margin very wide":
                    p("RIGHT MARGIN WIDE");
                    p("    You think/fear the future and do not really want to face");
                    p("upto it.  You like things to look beautifully arranged.");
                    break;
                case "Upper margin wide":
                    p("UPPER MARGIN WIDE");
                    p("    You have a low opinion of yoursel Or you want to become");
                    p("more than that you presently are.  Perhaps you feel that you have");
                    p("not been able to make the grade expected of you or perhaps he are");
                    p("just pessimistic.");
                    break;
                case "Upper margin narrow":
                    p("UPPER MARGIN NARROW");
                    p("    You do not make your distance from your elders/superiors.");
                    p("You show a dislike of formality and lack of respect. But you will");
                    p("show ambition.");
                    break;
                case "All margins normal":
                    p("NORMAL MARGIN ALL AROUND");
                    p("    You are just, disciplined and clear-hearted.  Motto of");
                    p("your life is, 'Live and let live'.");
                    break;
                case "All margins narrow":
                    p("NARROW MARGIN ALL AROUND");
                    p("    You  place  comfort  and  practical needs  ahead  of  good");
                    p("taste.  You may select a sofa primarily  because it is comfortable");
                    p("and reasonably priced, with  little  regard  for  its  appearance.");
                    p("Sometimes you show expansiveness,yet you are apt to save on little");
                    p("things.");
                    break;
                case "All margins wide":
                    p("WIDE MARGINS ALL AROUND");
                    p("    You seem to go hand-in-hand with a sensitive, artistic");
                    p("nature.  You may come near to being a VAIRAGI.");
                    break;
                case "All margins like a picture frame":
                    p("BEAUTIFICATION WITH REGARD TO MARGINS");
                    p("    You are of innately  good taste,aesthetic sense conditions");
                    p("everything you do.You have a setting for everything you do,possess");
                    p("a sense of the fitness of things & your good taste extends to your");
                    p("behaviour. You have an  instinctive  love  for  order, harmony and");
                    p("balance in your surroundings and often in your thinking, too.");
                    break;
            }

            // 2. Size
            if (input.Size == "Large size")
            {
                p("LARGE WRITING");
                p("    Large  writing is a sign of ambition, a desire to `think'");
                p("big.  You can be very successful unless you control carelessness.");
                p("You enjoy the limelight and being in the public eye.");
            }
            else if (input.Size == "Small size")
            {
                p("SMALL writing");
                p("    Your writing shows power of concentration and tendency to");
                p("be modest.  You like publicity  and  sometimes  have  feelings of");
                p("inferiority.  You tend to be objective in your outlook and prefer");
                p("to concentrate on details. You are cautious  by  nature  and  are");
                p("unwilling to express definite opinions.  Energies go to the brain");
                p("and everything is intellectualized.");
            }
            else if (input.Size == "Medium size")
            {
                p("MEDIUM SIZED WRITING");
                p("    As you write medium sized letters, you possess an normal,");
                p("methodical mind, devoid of pride and vulgar display. You are doer");
                p("rather than thinker.");
            }

            // 3. Slant
            p("SLANT (ANGLE OF INCLINATION)");
            p("    Whether left-slanted, vertical, rightward, varying angles.");
            p("Relates to introversion, extroversion, combination of both, show-");
            p("ing the person's approach to life.");

            if (input.Slant == "Left slant of writing")
            {
                p("LEFT SLANTED WRITING");
                p("    As your writing slopes to  the  left, you may be unwilling");
                p("to go out and fight  the world.  You take  interest in your homely");
                p("or indoor  affairs and possess ignoring attitude. You tend to stay");
                p("in your shells, hide your emotions and set up a defensive, passive");
                p("attitude. Though  you  possess intellectual brain yet your talents");
                p("will be recognized at a belated stage.");
            }
            else if (input.Slant == "Right slant of writing")
            {
                p("RIGHT SLANTED WRITING");
                p("    As your writing slants to the right, you come forward");
                p("to meet other people and fight the world.  You are demonstrative,");
                p("like to show your feelings and take an active part in life.If the");
                p("writing has an exaggerated slope,then the heart (emotions) of the");
                p("writer rules the head (reasoning).");
            }
            else if (input.Slant == "Varying slant of writing")
            {
                p("VARYING SLANT OF WRITING");
                p("    As your writing is sometimes  left  slanted and sometimes");
                p("right slanted.  Therefore, it  makes you  an unpredictable person");
                p("with changing moods and chanding inclinations.  You are unsettled");
                p("and experimenting with all kinds of thoughts and ideas, trying to");
                p("find the most acceptable way of life.");
            }
            else if (input.Slant == "Exaggerated (Abnormal) left or right slant of writing")
            {
                p("EXAGGERATED (ABNORMAL) SLOPE OF LETTERS");
                p("    Great emotional susceptibility and little control over");
                p("the  temperament.  This is also an indication of repression of");
                p("emotions resulting into unhealthy thoughts.");
            }
            else if (input.Slant == "Vertical or upright slant of writing")
            {
                p("VERTICAL OR UPRIGHT SLANT OF WRITING");
                p("    The closer the letters  are to being upright or vertical,");
                p("the more control does the writer have over himsel  You are full");
                p("of reasoning, calm,  self-reliance and a neutral attitude towards");
                p("most things. Thus,simplicity, subordination and idealistic nature");
                p("is indicated.");
            }

            // 4. Regularity
            if (input.Regularity == "Regular pattern")
            {
                p("REGULARITY IN WRITING");
                p("    Just as the writing is steady, disciplined and symmetri-");
                p("cal - so is the person.  He is unlikely tobe late for an appoint-");
                p("ment and requires a calm and ordered life.");
                p("    Typical jobs: Army, Navy or Air Force, or Civil Services.");
            }
            else if (input.Regularity == "Irregular pattern")
            {
                p("IRREGULARATY IN WRITING");
                p("    The writing mirrors the writer in an obvious way.  He");
                p("can be disorderly, lack discipline (do not like to be guided or");
                p("or reined by anyone) and be unsure of what he wants to do (being");
                p("creative), apart from pursuing variety and change.  People with");
                p("irregular writing may be highly original thinkers. They like to");
                p("to in unnecessary details of things, hence sometimes become fault");
                p("finding.");
            }

            // 5. Legibility
            if (input.Legibility == "Plain writing (without flourishes & legible)")
            {
                p("PLAIN WRITING (without flourishes & is legible)");
                p("    Because your writing is quite plain, it is an indication");
                p("of  clear thinking, frankness and good mental balance.  You want");
                p("tobe understood by others and are cooperative.");
            }
            else if (input.Legibility == "Illegible but neat")
            {
                p("ILLEGIBLE BUT NEAT WRITING");
                p("    It is an  indication  of ambiguity  or  sometimes  deceit.");
                p("Nobody else is likely to know what you are thinking  for  you may");
                p("give lip service to an idealistic  purpose  but  act in an under-");
                p("ground way.  Because  of  your  superior intellect, you can prove");
                p("much dangerous for your enemies.");
            }
            else if (input.Legibility == "Illegible and untidy")
            {
                p("ILLEGIBLE AND UNTIDY WRITING");
                p("    This is an indication  of  carelessness  in you.  You act");
                p("only when you are in mood or are activated for an action  of your");
                p("choice. You are hasty by nature and want to finish the undertaken");
                p("job as early as possible.");
            }
            else if (input.Legibility == "Uselss flourishes")
            {
                p("MANY FLOURISHES ATTACHED TO LETTERS");
                p("    You like the relatives or friends where your talents and");
                p("merits  are  recognized  though  they may not be fruitful to you");
                p("financially or otherwise.  In  some  persons  it  shows artistic");
                p("qualities.");
            }

            // 6. Pressure
            if (input.Pressure == "Heavy Pressure while Writing")
            {
                p("HEAVY PRESSURE ");
                p("    The writer is full of energy  and vitality  and  greater");
                p("sensuousness to forms, colour and  music. He feels deeply. He is");
                p("material and worldly. He  has  an  interest  in things, concrete");
                p("objects, work in which he uses physical energy.");
            }
            else if (input.Pressure == "Light Pressure while Writing")
            {
                p("LIGHT PRESSURE");
                p("    You are sensitive, soft-spoken  and perceptive.  You dis-");
                p("like the unpleasant things of life - the noise  and  the voilence");
                p(" - and prefer to concentrate on the finer aspects. You  are  more");
                p("strong mentally than physically.You are more interested in people");
                p("and social activity. Intuitive qualities  are also experienced by");
                p("you.");
            }

            // 7. Zones
            if (input.Zones == "1.Upper, Middle & Lower - all zones Equal")
            {
                p("ALL ZONES EQUAL");
                p("    People who stick to the this type have a good sense of");
                p("proportion.");
            }
            else if (input.Zones == "2.Upper Large, Middle & Lower Small")
            {
                p("UPPER ZONE LARGE, MIDDLE AND LOWER ZONES SMALL");
                p("    This writer is hard-working and aims high, but has little");
                p("social confidence of business sense.  Shows sensitivity, an emo-");
                p("tional nature, musical  responsiveness.   Writer  permits himself");
                p("emotional expression.");
            }
            else if (input.Zones == "3.Upper Large, Middle Small & Lower Large")
            {
                p("UPPER AND LOWER ZONES LARGE, MIDDLE ZONES SMALL");
                p("    In writing of this kind, high ambition is matched by");
                p("physical stamina and good business sense.  But the writer may");
                p("feel dissatisfied with his success and always be on the look-");
                p("out for something more.");
            }
            else if (input.Zones == "4.Upper Small, Middle Average & Lower Large")
            {
                p("LOWER ZONE LARGE, MIDDLE ZONE AVRAGE, UPPER ZONE SMALL");
                p("    This type of writer is very down to earth, with strong");
                p("instincts, and a good business sense.  He may have a sensual");
                p("nature.");
            }
            else if (input.Zones == "5.Upper Small, Middle Large & Lower Large")
            {
                p("MIDDLE AND LOWER ZONES LARGE, UPPER ZONE SMALL");
                p("    This writer has a good business sense and acts according");
                p("to his instincts.  He is socially self-confident.");
            }
            else if (input.Zones == "6.Upper Large, Middle Large & Lower Small")
            {
                p("UPPER AND MIDDLE ZONE LARGE, LOWER ZONE SMALL");
                p("    This is a sign of great ambition and self-confidence.");
                p("But the writer's personality is very shallow.  If the downward");
                p("strokes are extremely stunted, it could be that he suppresses");
                p("his instincts too much.");
            }
            else if (input.Zones == "7.Upper Small, Middle Large & Lower Small")
            {
                p("MIDDLE ZONE LARGE, UPPER AND LOWER ZONES SMALL");
                p("    People who give their letters large bodies but little");
                p("else live for the present.  They enjoy gossip and like being");
                p("socially involved.  They are not over interested in making money");
                p("Women tend to write like this.");
            }

            // 8. Dominating Zone
            if (input.ZoneDominating == "1.Dominating Upper Zone")
            {
                p("DOMINATING UPPER ZONE");
                p("    Dominating upper zone in your handwriting shows that you");
                p("are imaginative and idealistic. Fantasies and dreams are predomi-");
                p("nantly marked in you.  Dreams are generally beyond your  reach or");
                p("you feel yourself unsatisfied without any apparent cause.");
            }
            else if (input.ZoneDominating == "2.Dominating Middle Zone")
            {
                p("DOMINATING MIDDLE ZONE");
                p("    You are adjustable by nature and cope with  the reality of");
                p("everyday life. You function well in relation to the outside world.");
                p("Your work  may be a practical solution to your problems not fulfil");
                p("you emotionally, but having made the compromise, you may accept it");
                p("philosophically and find expression  for  your  repressed needs in");
                p("hobbies. Or you may become dependent  on  others without realizing");
                p("your potential for enjoying independence.You can cope with reality");
                p("on a common sense basis.  Fantasies do  not push you to strive for");
                p("goals beyond your goals.  You  have  felt  secure  and  loved from");
                p("childhood and do  not  need to  retreat into fantasy  for love and");
                p("security.");
            }
            else if (input.ZoneDominating == "3.Dominating Lower Zone")
            {
                p("DOMINATING LOWER ZONE");
                p("    You love sports and outdoor activity.  Also shows that");
                p("you are quite capable of satisfying your life partner.");
            }

            // 9. Lines
            p("BASICS ABOUT LINES (FALLING Or RISING)");
            p("    Whether ascending,descending,wavy and uneven (disturbed).");
            p("Relates to spirits and moods, attitudes, feelings; tells if the");
            p("person is optimistic, pessimistic, skeptical, cynical, buoyant,");
            p("cheerful, ambitious; if downward, relates to depression, morbi-");
            p("dity, unhappiness,hopelessness, or lack of physical vitality.");

            if (input.Lines == "1.Text increasing as we read on (beginning-end)")
            {
                p("TEXT INCREASING IN SIZE TOWARDS THE END OF LINE/WORD");
                p("    A tendency to  impulsiveness  overcoming  caution in you.");
                p("Generally arising from the tendencies of the emotions to override");
                p("your cool reasoning.  It is a  sign  of  frankness,  honesty  and");
                p("sincerity.  During  childhood  you  were like the child who says,");
                p("My mother days to tell you that she is not home.");
            }
            else if (input.Lines == "2.Text decreasing as we read on (beginning-end)")
            {
                p("TEXT DECREASING IN SIZE TOWARDS THE END OF LINE/WORD");
                p("    It indicates that people feel you cunning.  You are being");
                p("considered cloaking the real meaning of your conversation or your");
                p("actions.  Discretion, tact and  diplomacy are all felt as you are");
                p("inclined to close in, tone down, become cautious in your words or");
                p("action.");
            }
            else if (input.Lines == "3.Text equal in size in a line (beginning to end)")
            {
                p("TEXT EQUAL IN SIZE IN A LINE (BEGINNING TO END)");
                p("    As size of letters/words is almost equal throughout a");
                p("line, it  indicates  an orderly, placid and unemotional mind.");
            }

            // 10. Line direction
            if (input.LineDirection == "1.Downward slope of lines")
            {
                p("DESCENDING OR FALLING LINES");
                p("    Purposeful, well-balanced people  who  normally  write  in");
                p("straight lines can find their lines   suddenly  sinking when  they");
                p("are overworked or ill.  But If this writing is a  regular  feature");
                p("in your case, it indicates that you  are  pessimist.  You are also");
                p("affected by fatigue, discouragement and fatalism.");
            }
            else if (input.LineDirection == "2.Upward slope of lines")
            {
                p("ASCENDING OR RISING LINES");
                p("    You are an optimist.You refuse to let anything affect your");
                p("good mood and high hopes. This is a good sign of great ambition of");
                p("you enabling you to feel well prepared to overcome the obstacles of");
                p("your life.");
            }
            else if (input.LineDirection == "3.Concave lines")
            {
                p("CONCAVE TYPE LINES");
                p("    You have control over your passions.  Pleasure and pain");
                p("are indifferent  to you.  You will show great courage in facing");
                p("difficulties.");
            }
            else if (input.LineDirection == "4.Convex lines")
            {
                p("CONVEX TYPE LINE DIRECTION");
                p("    You lack physical stamina, or there is lack of interest");
                p("in you in initiating any enterprise.");
            }
            else if (input.LineDirection == "5.Horizontal lines")
            {
                p("HORIZONTAL LINES");
                p("    You  are  disciplined,  punctual,  orderly,  clear-minded,");
                p("logical  and  do  not care a  fig  for vain  hopes or  unjustified");
                p("fears.");
            }

            // 11. Space between lines
            if (input.LinesSpace == "1.Wide space between the lines")
            {
                p("WIDE SPACE BETWEEN WORDS/LINES");
                p("    Because you leave large gaps  between  your  words/lines,");
                p("therefore, you are clear minded. You find yourself unable to con-");
                p("ceal any secret, somehow you give an hint to the listner. It is a");
                p("sign of broadmindedness or carelessness in you.");
            }
            else if (input.LinesSpace == "2.Narrow space between the lines")
            {
                p("NARROW SPACE BETWEEN LINES");
                p("    Notice how the loops of the top line get mixed up with");
                p("the loops of the bottom line.  They mingle together and justle");
                p("each other.  People who write like this are not clear-thinking");
                p("or well organised.");
                p("    There is very small space  between the words written you,");
                p("therefore, you like people  around you most of the time.  You can");
                p("be indiscriminate about his choice of friends.");
            }
            else if (input.LinesSpace == "3.Well/Equal space between the lines")
            {
                p("WELL SPACED WORDS/EQUAL SPACE BETWEEN THE LINES");
                p("    This shows that you are of a balanced personality.");
                p("You like an orderly, disciplined and punctual life.");
            }
            else if (input.LinesSpace == "4.Unequal space between the lines")
            {
                p("UNEQUAL SPACE BETWEE WORDS/LINES");
                p("    This is an indication  of artistic  nature  and  versatile");
                p("personality.");
            }

            // 12. Width in words
            if (input.WidthWords == "Wide word spacing")
            {
                p("WIDE WORD SPACING");
                p("    Either this is an indication of carelessness in you or");
                p("clear mindedness.");
            }
            else if (input.WidthWords == "Narrow word spacing")
            {
                p("NARROW WORD SPACING");
                p("    You like people around you most of the time.  You can be");
                p("indiscriminate about your choice of friends.");
            }

            // 13. Terminal of words
            if (input.TerminalOfWords == "Ascending terminal of words")
            {
                p("     Shows aspiration, of even disposiltion and of");
                p("pleasantry.  These people must have other people around to be");
                p("happy, and they tend to act in such a way that others are ");
                p("attracted to them.  Shows gratitude and optimism.");
            }
            else if (input.TerminalOfWords == "Descending terminal of words")
                p("     Practical mindedness and love of money");
            else if (input.TerminalOfWords == "Horizontal (without hook) terminal of words")
                p("     Generosity, kindness, affection and curiosity.");
            else if (input.TerminalOfWords == "Horizontal (with hook) terminal of words")
                p("     Determination and tenacity of purpose.");
            else if (input.TerminalOfWords == "Short (Narrower) terminal of words")
                p("     Economical nature, sometimes depression.");
            else if (input.TerminalOfWords == "Enlarged terminal of words")
                p("     Extravaganced, generosity, exaltation.");
            else if (input.TerminalOfWords == "Heavy pressure on terminal of words")
                p("     Shows possessiveness.");
            else if (input.TerminalOfWords == "Ending of words with curved line")
                p("     Deception, miserliness.");
            else if (input.TerminalOfWords == "Graceful ending of words")
            {
                p("     Fond of harmony, rhythm, beauty in nature and are ");
                p(" themselves in harmony with it.");
            }
            else if (input.TerminalOfWords == "Terminal of words turning back")
                p("     Conflicting ideas, hesitancy.");

            // 14. Thin/thick words
            if (input.ThinThickWords == "Thin strokes (clearly marked - threaded are illegible)")
            {
                p("THIN STROKES");
                p("    Thin or sharp writing often suggests a puritan streak, a");
                p("lack of sensuality and interests that are predominantly intellec-");
                p("tual and spiritual.");
            }
            else if (input.ThinThickWords == "Thick strokes (brush like)")
            {
                p("THICK STROKESE");
                p("    These are thick, brushlike strokes. People who write in");
                p("this way tend to be self-indulgent.  They enjoy life and want");
                p("all the good things.  The blurred outline suggests sensuality");
                p("and softness.");
                p("    Typical jobs: Gardening, breeding, farming, or anything");
                p("that means living close to nature.  People with this kind of");
                p("writing can be restaurateurs or publicans.");
            }
            else if (input.ThinThickWords == "Threadlike writing (strokes)")
            {
                p("THREAD LIKE WRITING");
                p("    People who write in this thread-like  way  are  insecure,");
                p("uncertain and are unable to make definite, clear-cut decisions.");
                p("If this is a rapid scrawl, is an indication of precipitation and");
                p("lack of concentration.  Writing can become thread-like when the");
                p("writer is overworked, under strain and finding it difficult gene-");
                p("rally to make up his mind.");
            }

            // 15. Width between letters
            if (input.WidthOfLetters == "Narrow width between letters")
            {
                p("NARROW WIDTH BETWEEN LETTERS/WORDS");
                p("    You tend to hold restricted views.  You  are disciplined");
                p("and have inner strength, but all  this  can be hidden  beneath a");
                p("cloak of shyness and inhibition.  People feel that you are some-");
                p("times economical to the point of meanness.");
                p("    There is very small space  between the words written you,");
                p("therefore, you like people  around you most of the time.  You can");
                p("be indiscriminate about his choice of friends.");
            }
            else if (input.WidthOfLetters == "Broad width between letters")
            {
                p("BROAD WIDTH BETWEEN LETEERS/WORDS");
                p("    You talk and move freely,  and  prefer  to  travel as much");
                p("as your  resources  permit.  You set out to achieve your goal with");
                p("great purpose, but may ruin everything by doing something rash and");
                p("uncontrolled.You are hasty,sometimes irresponsible and extravagant");
                p("lacking the sense of proportion.");
            }
            else if (input.WidthOfLetters == "Normal width between letters")
            {
                p("WELL-SPACED WORDS/LETTERS");
                p("    You  are  punctual, disciplined.  You  are  neither irres-");
                p("ponsible  or  extravagant  nor meanminded.");
                p("    This shows that you are of a balanced personality.");
                p("You like an orderly, disciplined and punctual life.");
            }

            // 16. Joining between letters
            if (input.JoiningLetters == "Disconnected letters")
            {
                p("DISCONNECTED LETTERS ");
                p("    As you do not join your letters  together,  it  indicates");
                p("that you concentrate on detail rather than the whole.  You can be");
                p("the kind of boss who does not apparently notice all your subordi-");
                p("nates have achieved, but picks on the  one  mistake.  But you are");
                p("brilliant, come up with original ideas.");
            }
            else if (input.JoiningLetters == "Connected letters")
            {
                p("CONNECTED LETTERS");
                p("    The person who links his letters together sees the");
                p("logical order in which things ought to be done and problems");
                p("solved.  His conversatiion flows easily and he mixes well with");
                p("other people because he understands relationships. It also shows");
                p("diligence, conscientiousness and general efficiency.");
                p("    If letters are not so beautifully joined, it shows an");
                p("enthusiastic but hasty nature, the type of person who has some-");
                p("thing to say, and loses as little time as possible in saying it.");
                p("He is frank in expression an opinion.");
            }
            else if (input.JoiningLetters == "Gap between 1st & following letters")
            {
                p("GAP BETWEEN THE 1ST LETTER & FOLLOWING LETTERS OF A WORD");
                p("    This is very good  sign to have  in one's  writing.  This");
                p("shows that you  possess  an  intuitive  nature or you see what is");
                p("likely to happen and make the necessary preparations.");
            }
            else if (input.JoiningLetters == "Gaps with regularity after every 3-4 letters")
            {
                p("GAPS WITH REGULARITY, AFTER EVERY 3-4 LETTERS OF A WORD");
                p("    This is a very good sign to have in your handwriting.This");
                p("is an indication of mental  balance and an ability for consistent");
                p("and logical thought in you.");
            }

            // 17. Forms of letters
            if (input.FormsOfLetters == "Angular form of letters")
            {
                p("ANGLULAR WRITING");
                p("    Your writing is a script full of angles, so,it shows that");
                p("you are unyielding, exacting, often demanding and intolerant. You");
                p("are set in your habits - rigid & inflexible,and generally without");
                p("humor.  You are firm, strong minded, uncompromising and tense.You");
                p("have little sensitivity to other people.");
            }
            else if (input.FormsOfLetters == "Arcades form of letters")
            {
                p("ARCADE LIKE WRITING");
                p("    An arcade is a covered avenue or walk, shuttering out");
                p("the outside world.  The writer, in a similar gesture, covers");
                p("his thoughts, offering a formal face to the world.  He does");
                p("not like consulting others about what he considers his own");
                p("business, but prefers to make up his own mind.  High, arched");
                p("arcades are often found in the writing of sculptors, artists");
                p("and others who concentrate on shape and form.");
            }
            else if (input.FormsOfLetters == "Garlands form of letters")
            {
                p("GARLAND LIKE WRITING");
                p("    You are friendly,receptive, kind-hearted and lacking agg-");
                p("ression. Shows  a  keen  mind and a gentle  nature, with yielding");
                p("emotions.  It also indicates  that  there is an inner conflict in");
                p("you, of mental maturity and emotional immaturity.");
            }
            else if (input.FormsOfLetters == "Round form of letters")
            {
                p("ROUNDED LETTERS");
                p("    It shows  that  you are submissive.  You are obedient to");
                p("your elders or superiors and strictly follow the rules and regu-");
                p("lations of society. You are  yielding,  kind-heartedness  with a");
                p("tactful nature.");
            }

            // 18. Types of loops
            if (input.TypeOfLoops == "Compressed loops")
            {
                p("COMPRESSED LOOP");
                p("     Show emotional depression, emotional tension, the result");
                p("of inhibitions and fears.");
            }
            else if (input.TypeOfLoops == "Inflated lower part of loop")
            {
                p("INFLATED LOOPS");
                p("     Domination of mind over the body.  Sensitivity, an emotional,");
                p("musical responsiveness, genrosity and sympathy");
            }

            // 19. Upper loops (preserves Graphology.vb line 677 TypeOfLoops check quirk!)
            if (input.LoopUpper == "Inflated loops above the line")
            {
                p("     Domination of mind over the body.  Sensitivity, an emotional,");
                p("musical responsiveness and generosity.");
            }
            else if (input.LoopUpper == "High upper loops (as in k, h, l)")
            {
                p("Shows imagination, idealism, dreams, fantasies and religious");
                p("tendencies with superstitions overtones.  He has set");
            }
            else if (input.LoopUpper == "Compressed upper loops (as in k, h, l)")
            {
                p("     Shows emotional repression, emotional tension, the result of");
                p("inhibitions and fears.");
            }
            else if (input.TypeOfLoops == "Elimination of initial stroke on the loop")
            {
                p("     Intellectuality.  Does not waste time and energy.");
            }
            else if (input.LoopUpper == "Broken upper loop")
            {
                p("     This is an indication of chest or head problem.");
            }

            // 20. Lower loops
            if (input.LowerLoop == "Inflated lower loops")
            {
                p("     Writer concentrates chiefly on the physical side of things");
                p("and prefers outdoor work to any kind of study");
            }
            else if (input.LowerLoop == "No lower loops")
                p("     Shows good judgement in the writer.");
            else if (input.LowerLoop == "Short ineffectual lower loops")
                p("     Shows muscular weakness or other devitalisation.");
            else if (input.LowerLoop == "Angular lower loops")
            {
                p("     Shows aggresiveness and obstinacy.  Writer do not");
                p("give up without a struggle.");
            }
            else if (input.LowerLoop == "Rightward turn on a down stroke")
            {
                p("Showing generosity, sympathy and interest in people and a");
                p("desire to contribute in some way to bring the greatest good");
                p("to the greatest.");
            }
            else if (input.LowerLoop == "Double loop in the lower part")
            {
                p("     Indication of a peculiarity that stems from physical factors.");
                p("This also shows that the writer can be described as being compulsively");
                p("persistent.");
            }
            else if (input.LowerLoop == "Return stroke to the left on the lower part")
            {
                p("     Shows clannishness, also an exacting quality in the writer and a ");
                p("tendency to be ceremonious about petty details.");
            }
            else if (input.LowerLoop == "Broken lower loops")
                p("     Writer may have something wrong with his legs.");
            else if (input.LowerLoop == "Whorl type incurve on the stem")
            {
                p("     Shows sensitivity, points to some peculiarity or");
                p("eccentricity.");
            }

            // 21. Signatures
            p("SIGNATURES");
            switch (input.Signatures)
            {
                case "1.Absence of any fluorishes":
                    p("Absence of any Fluorishes");
                    p("     Modesty.");
                    break;
                case "2.Underlining, downward slanting strokes, not joined to the name":
                    p("Underlining, downward slanting strokes, not joined to the name");
                    p("     Strong but cautious nature");
                    break;
                case "3.Underlining, straight/curved stroke, joined to the name":
                    p("Underlining, straight/curved stroke, joined to the name");
                    p("     Resolution and a nature which is quick to take revenge.");
                    break;
                case "4.Underlining, straight/curved stroke not joined to the name":
                    p("Underlining, straight/curved stroke not joined to the name");
                    p("     Great strength of will.");
                    break;
                case "5.Underlining a stroke which curves back horizontally":
                    p("Underlining a stroke which curves back horizontally");
                    p("     Grudge bearing, unforgiving nature.");
                    break;
                case "6.Underlining a curved 'cock screw' flourish":
                    p("Underlining a curved 'cock screw' flourish");
                    p("     Cunning and dishonesty for opponents.");
                    break;
                case "7.Underlining wavy or curly somewhat horizontal line":
                    p("     Company of criminals.");
                    break;
                case "8.Underlining or followed by a knotted lasso":
                    p("     Shows skillfulness in the writer especially in manual work.");
                    break;
                case "9.Followed by a curved upward stroke":
                    p("     Shows ambition in the writer and good humour.");
                    break;
                case "10.Followed by an almost vertical line":
                    p("     Conceipt and spite.");
                    break;
                case "11.Followed by a downward stroke of more than 1 curve":
                    p("Cheerfulness and good nature.");
                    break;
                case "12.Followed by a dog":
                    p("     Prudence and self-consciousness.");
                    break;
                case "13.Followed by a hooked line":
                    p("     Pugnacity.");
                    break;
                case "14.Followed by an angular backstroke":
                    p("     Great physical energy, brusqueness.");
                    break;
                case "15.Covered with a surrounding stroke (oval like coverage)":
                    p("     Secretiveness and wariness.");
                    break;
                case "16.Covered with many surrounding strokes (oval like coverage)":
                    p("     Affectation, lack of consideration and disdainfulness.");
                    break;
                case "17.Covered with a curved and complicated flourish":
                    p("     Deceiptfulness coupled with ability.");
                    break;
                case "18.Showing signs of retracing (overwriting/cutting)":
                    p("     Nervousness and a wandering mind.");
                    break;
                case "19.Size larger than ordinary writing":
                    p("     Confidence and forcefulness.");
                    break;
                case "20.Size smaller than ordinary writing":
                    p("     Modesty and affectation.");
                    break;
            }

            string header = Space(iLM) + "NIRMALA ASTROLOGY, 58-A/ST-3, SIDHU COLONY, BHADSON ROAD, PATIALA\r\n" +
                            Space(iLM) + "                 Contact: 2361787, 9855110123\r\n\r\n";
            ctx.Tx = header + ctx.Tx;
            return ctx.Tx;
        }
    }
}
