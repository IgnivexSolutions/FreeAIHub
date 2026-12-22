namespace FreeAIHub.Services.AI;

public class AIToolDefinition
{
    public string Slug { get; set; } = string.Empty;
    public string Route => $"/{Slug}";
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string ShortDescription { get; set; } = string.Empty;
    public string Intro { get; set; } = string.Empty;
    public string Icon { get; set; } = "bi-stars";
    public string PrimaryInputLabel { get; set; } = "Topic or Input";
    public string PrimaryInputPlaceholder { get; set; } = string.Empty;
    public string SecondaryInputLabel { get; set; } = "Tone / Style / Audience";
    public string SecondaryInputPlaceholder { get; set; } = "Clear, professional, and engaging";
    public string SystemPrompt { get; set; } = string.Empty;
    public bool IsPopular { get; set; }
    public bool IsRecentlyAdded { get; set; }
    public List<string> Tips { get; set; } = new();
}

public static class AIToolCatalog
{
    public static readonly List<AIToolDefinition> AdditionalTools = new()
    {
        new AIToolDefinition
        {
            Slug = "ai-youtube-title-generator",
            Name = "AI YouTube Title Generator",
            Category = "YouTube & Video",
            ShortDescription = "Generate clickable, honest YouTube video titles tailored to your topic and audience.",
            Intro = "Create high-clarity YouTube titles that balance curiosity and search intent without clickbait.",
            Icon = "bi-youtube",
            PrimaryInputLabel = "Video Topic",
            PrimaryInputPlaceholder = "e.g., How to build a budget home desk setup for studying",
            SecondaryInputLabel = "Target Audience & Style",
            SecondaryInputPlaceholder = "e.g., College students, practical and concise",
            SystemPrompt = "You are a YouTube content strategist. Generate 8 distinct, honest, high-CTR YouTube titles for the user's topic. Number them 1 to 8 and include character counts.",
            IsPopular = true,
            Tips = new() { "Keep core keywords near the start of the title.", "Aim for 45 to 60 characters so titles don't truncate on mobile." }
        },
        new AIToolDefinition
        {
            Slug = "ai-youtube-description-generator",
            Name = "AI YouTube Description Generator",
            Category = "YouTube & Video",
            ShortDescription = "Draft structured YouTube descriptions with hooks, chapter placeholders, and CTAs.",
            Intro = "Produce clean, search-friendly YouTube video descriptions ready to paste into YouTube Studio.",
            Icon = "bi-card-text",
            PrimaryInputLabel = "Video Topic & Key Points",
            PrimaryInputPlaceholder = "e.g., Beginner Python tutorial covering variables, loops, and functions",
            SecondaryInputLabel = "Channel Style / Call to Action",
            SecondaryInputPlaceholder = "e.g., Friendly educational tone, subscribe CTA",
            SystemPrompt = "You are a YouTube SEO assistant. Write a complete YouTube video description with: 1) Strong 2-line hook, 2) What viewers will learn, 3) Chapter timestamps placeholder, 4) Call to action, and 5) 3 relevant hashtags.",
            Tips = new() { "Put the most important summary in the first two lines before 'Show more'." }
        },
        new AIToolDefinition
        {
            Slug = "ai-youtube-script-outline",
            Name = "AI YouTube Script Outline",
            Category = "YouTube & Video",
            ShortDescription = "Turn any video idea into a timed, section-by-section YouTube script outline.",
            Intro = "Plan your pacing before writing full dialogue with a structured hook, body, and outro outline.",
            Icon = "bi-list-ol",
            PrimaryInputLabel = "Video Idea",
            PrimaryInputPlaceholder = "e.g., 5 study habits that actually improved my grades",
            SecondaryInputLabel = "Target Video Length",
            SecondaryInputPlaceholder = "e.g., 8 minutes",
            SystemPrompt = "Create a detailed YouTube video script outline with timestamps, hook, main talking points, B-roll ideas, and outro CTA.",
            IsRecentlyAdded = true,
            Tips = new() { "Use the outline to record a quick test run before scripting word-for-word." }
        },
        new AIToolDefinition
        {
            Slug = "ai-instagram-caption-generator",
            Name = "AI Instagram Caption Generator",
            Category = "Social Media",
            ShortDescription = "Create engaging Instagram captions with hooks and calls to action.",
            Intro = "Generate multiple caption variations tailored to your post topic, mood, and audience.",
            Icon = "bi-instagram",
            PrimaryInputLabel = "What is your post about?",
            PrimaryInputPlaceholder = "e.g., Launching my first portfolio website after 3 months of learning",
            SecondaryInputLabel = "Tone & Length",
            SecondaryInputPlaceholder = "e.g., Inspiring, medium length, include question CTA",
            SystemPrompt = "Write 4 distinct Instagram captions for the user's post: 1) Short & punchy, 2) Storytelling, 3) Value/Tips, 4) Question-led engagement. Include relevant hashtags at the end.",
            IsPopular = true,
            Tips = new() { "Lead with a strong first line to earn the 'more' tap." }
        },
        new AIToolDefinition
        {
            Slug = "ai-hashtag-generator",
            Name = "AI Hashtag Generator",
            Category = "Social Media",
            ShortDescription = "Generate balanced sets of niche and broad hashtags for social posts.",
            Intro = "Build relevant hashtag groups for Instagram, LinkedIn, YouTube Shorts, and TikTok.",
            Icon = "bi-hash",
            PrimaryInputLabel = "Post Topic or Niche",
            PrimaryInputPlaceholder = "e.g., UI/UX design tips for mobile apps",
            SecondaryInputLabel = "Platform",
            SecondaryInputPlaceholder = "e.g., Instagram & LinkedIn",
            SystemPrompt = "Generate 15 relevant, non-spammy hashtags grouped into Broad (5), Niche (5), and Specific (5) for the given topic and platform.",
            Tips = new() { "Mixing broad and niche tags helps smaller accounts get discovered." }
        },
        new AIToolDefinition
        {
            Slug = "ai-email-writer",
            Name = "AI Email Writer",
            Category = "Writing & Productivity",
            ShortDescription = "Draft clear, polite, and actionable emails for work, clients, or university.",
            Intro = "Generate structured emails with a clear subject line, concise body, and polite sign-off.",
            Icon = "bi-envelope-paper",
            PrimaryInputLabel = "Email Purpose & Key Details",
            PrimaryInputPlaceholder = "e.g., Follow up with a client about the website redesign proposal sent last Tuesday",
            SecondaryInputLabel = "Tone & Recipient",
            SecondaryInputPlaceholder = "e.g., Professional and warm, addressed to Sarah",
            SystemPrompt = "Write a clear, concise, professional email with a specific Subject line, greeting, body, and sign-off based on the user's details.",
            IsPopular = true,
            Tips = new() { "Always double-check names, dates, and attachments before sending." }
        },
        new AIToolDefinition
        {
            Slug = "ai-resume-generator",
            Name = "AI Resume Generator",
            Category = "Career & Writing",
            ShortDescription = "Create ATS-friendly resume summaries and impact-focused bullet points.",
            Intro = "Turn your experience, skills, and target role into a clean, structured resume draft.",
            Icon = "bi-file-earmark-person",
            PrimaryInputLabel = "Role, Experience & Skills",
            PrimaryInputPlaceholder = "e.g., Junior .NET Developer, 1 year internship, C#, ASP.NET Core, SQLite, built internal dashboard",
            SecondaryInputLabel = "Target Job Title",
            SecondaryInputPlaceholder = "e.g., Backend Software Engineer",
            SystemPrompt = "Create an ATS-friendly resume draft with: Professional Summary, Core Skills, Experience bullet points using action verbs, and Education placeholder. Never invent fake metrics; use [X%] placeholders if needed.",
            IsPopular = true,
            Tips = new() { "Replace any metric placeholders with your real verified numbers." }
        },
        new AIToolDefinition
        {
            Slug = "ai-cover-letter-generator",
            Name = "AI Cover Letter Generator",
            Category = "Career & Writing",
            ShortDescription = "Write tailored cover letters connecting your skills to a job description.",
            Intro = "Draft a focused, one-page cover letter customized to your target company and role.",
            Icon = "bi-file-text",
            PrimaryInputLabel = "Your Background & Target Role",
            PrimaryInputPlaceholder = "e.g., Applying for Digital Marketing Intern at Acme Corp; skilled in SEO and content writing",
            SecondaryInputLabel = "Tone",
            SecondaryInputPlaceholder = "e.g., Confident, concise, and enthusiastic",
            SystemPrompt = "Write a tailored 3-paragraph cover letter highlighting relevant skills, motivation for the role, and a polite closing.",
            IsRecentlyAdded = true,
            Tips = new() { "Mention one specific project or achievement that matches the job." }
        },
        new AIToolDefinition
        {
            Slug = "ai-story-generator",
            Name = "AI Story Generator",
            Category = "Creative Writing",
            ShortDescription = "Generate original short stories, bedtime tales, and creative fiction.",
            Intro = "Create engaging stories with vivid settings, dialogue, and a satisfying arc.",
            Icon = "bi-book",
            PrimaryInputLabel = "Story Idea, Characters & Setting",
            PrimaryInputPlaceholder = "e.g., A curious young inventor in Lahore builds a solar-powered lantern that projects constellations",
            SecondaryInputLabel = "Genre, Audience & Length",
            SecondaryInputPlaceholder = "e.g., Children's adventure story, warm tone, ~500 words",
            SystemPrompt = "Write a complete, engaging story with a clear beginning, middle, climax, and resolution based on the user's premise.",
            IsPopular = true,
            Tips = new() { "Specify the target age group or genre for the best pacing." }
        },
        new AIToolDefinition
        {
            Slug = "ai-image-prompt-enhancer",
            Name = "AI Image Prompt Enhancer",
            Category = "Prompt Engineering",
            ShortDescription = "Expand simple ideas into detailed, vivid prompts for AI image models.",
            Intro = "Transform short phrases into structured prompts specifying lighting, composition, and style.",
            Icon = "bi-magic",
            PrimaryInputLabel = "Basic Image Idea",
            PrimaryInputPlaceholder = "e.g., A cozy coffee shop on a rainy evening",
            SecondaryInputLabel = "Desired Style",
            SecondaryInputPlaceholder = "e.g., Cinematic photography, warm lighting",
            SystemPrompt = "Enhance the user's image idea into 3 detailed text-to-image prompt variations (Photorealistic, Cinematic, and Artistic) plus a concise negative prompt.",
            IsRecentlyAdded = true,
            Tips = new() { "Copy any enhanced prompt directly into the FreeAIHub AI Image Generator." }
        },
        new AIToolDefinition
        {
            Slug = "ai-video-prompt-enhancer",
            Name = "AI Video Prompt Enhancer",
            Category = "Prompt Engineering",
            ShortDescription = "Craft motion-rich prompts with camera movement and pacing for AI video.",
            Intro = "Turn static ideas into dynamic video prompts describing subject motion, camera angle, and atmosphere.",
            Icon = "bi-camera-reels",
            PrimaryInputLabel = "Basic Video Scene Idea",
            PrimaryInputPlaceholder = "e.g., Drone flying over green mountain valleys at sunrise",
            SecondaryInputLabel = "Camera & Mood",
            SecondaryInputPlaceholder = "e.g., Slow aerial push-in, golden hour, serene",
            SystemPrompt = "Rewrite the user's idea into 3 motion-focused AI video prompts specifying camera movement, subject action, lighting, and pacing.",
            IsRecentlyAdded = true,
            Tips = new() { "Describe one clear camera motion per shot for cleaner video results." }
        },
        new AIToolDefinition
        {
            Slug = "ai-blog-outline-generator",
            Name = "AI Blog Outline Generator",
            Category = "Writing & SEO",
            ShortDescription = "Build SEO-friendly H2/H3 blog outlines with key talking points and FAQs.",
            Intro = "Plan comprehensive, reader-first blog posts before writing.",
            Icon = "bi-journal-richtext",
            PrimaryInputLabel = "Blog Topic & Target Keyword",
            PrimaryInputPlaceholder = "e.g., Best study techniques for university exams",
            SecondaryInputLabel = "Target Reader & Intent",
            SecondaryInputPlaceholder = "e.g., University students looking for practical tips",
            SystemPrompt = "Generate an SEO-friendly blog post outline including: Suggested H1 Title, Meta Description, Introduction hook, 4-5 H2 sections with H3/bullet points, Conclusion, and 3 FAQ questions.",
            Tips = new() { "Structure sections around real questions readers ask." }
        }
    };

    public static AIToolDefinition? GetBySlug(string slug)
        => AdditionalTools.FirstOrDefault(t => t.Slug.Equals(slug, StringComparison.OrdinalIgnoreCase));
}
