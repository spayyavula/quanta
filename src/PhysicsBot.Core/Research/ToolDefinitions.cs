namespace PhysicsBot.Core.Research;

public record ToolDefinition(
    string ToolType,
    string DisplayName,
    string Icon,
    string Description,
    string AccentColor,
    IReadOnlyList<StepDefinition> Steps);

public record StepDefinition(
    int Index,
    string Label,
    string InputLabel,
    string? InputPlaceholder,
    string SystemPrompt,
    string UserPromptTemplate,
    bool IsAutoGenerate = false);

public static class ToolRegistry
{
    private static readonly List<ToolDefinition> _tools = new()
    {
        ExperimentDesign(),
        ReportWriter(),
        DataAnalysis(),
        ProblemSolver(),
        ConceptExplorer(),
    };

    public static IReadOnlyList<ToolDefinition> GetAll() => _tools;

    public static ToolDefinition? Get(string toolType) =>
        _tools.FirstOrDefault(t => t.ToolType == toolType);

    private static ToolDefinition ExperimentDesign() => new(
        "ExperimentDesign", "Experiment Designer", "\U0001F52C",
        "Design a complete physics experiment with variables, methodology, error analysis, and a formal plan.",
        "#40c057",
        new StepDefinition[]
        {
            new(0, "Overview", "Experiment Idea",
                "Describe the physics phenomenon you want to investigate, your hypothesis, and what you hope to demonstrate...",
                ExperimentSystemPrompt,
                "The student wants to design a physics experiment.\n\nExperiment idea:\n{input}\n\nProvide a clear, structured overview:\n1. Restate the research question precisely\n2. Formulate a testable hypothesis using physics principles\n3. Identify the relevant physics domain and key concepts\n4. Outline what the experiment should demonstrate\n5. Note any assumptions being made\n\nUse LaTeX for any equations: inline $...$ and display $$...$$."),

            new(1, "Variables", "Variables & Controls",
                "Based on the overview, describe the key variables you plan to measure and control...",
                ExperimentSystemPrompt,
                "Experiment overview:\n{previous_steps}\n\nStudent's input on variables:\n{input}\n\nProvide a comprehensive variable analysis:\n1. **Independent Variable(s)** — what will be systematically changed, with units and range\n2. **Dependent Variable(s)** — what will be measured, with units and expected instrument precision\n3. **Controlled Variable(s)** — what must be kept constant and how\n4. **Confounding Variables** — potential sources of unwanted variation and mitigation strategies\n\nPresent variables in a clear table format. Use LaTeX for equations."),

            new(2, "Methodology", "Experimental Method",
                "Describe your planned apparatus, measurement techniques, and procedure...",
                ExperimentSystemPrompt,
                "Experiment context:\n{previous_steps}\n\nStudent's methodology input:\n{input}\n\nDesign a rigorous experimental methodology:\n1. **Apparatus List** — every piece of equipment with specifications (resolution, range, manufacturer if relevant)\n2. **Experimental Setup** — how equipment is arranged (describe clearly enough to replicate)\n3. **Step-by-Step Procedure** — numbered instructions, detailed enough for another student to follow\n4. **Measurement Protocol** — how each variable is measured, number of repetitions (minimum 5), time intervals\n5. **Safety Precautions** — specific hazards for this experiment and mitigations\n6. **Data Recording** — template table structure for raw data collection\n\nUse LaTeX for equations and SI units throughout."),

            new(3, "Error Analysis", "Error Considerations",
                "Describe any known sources of error or uncertainty in your measurements...",
                ExperimentSystemPrompt,
                "Experiment design so far:\n{previous_steps}\n\nStudent's error considerations:\n{input}\n\nCreate a comprehensive error analysis plan:\n1. **Systematic Errors** — list each source, direction of bias, and how to minimize or correct\n2. **Random Errors** — list each source and how to reduce (e.g., averaging)\n3. **Instrument Uncertainties** — absolute and percentage uncertainty for each measurement\n4. **Uncertainty Propagation** — derive the formula for uncertainty in the final result using:\n   $$\\delta f = \\sqrt{\\sum_i \\left(\\frac{\\partial f}{\\partial x_i}\\right)^2 (\\delta x_i)^2}$$\n5. **Statistical Analysis Plan** — how to calculate mean, standard deviation, standard error\n6. **Significant Figures** — appropriate number for each quantity\n7. **Percentage Error** — how to compare with theoretical/accepted values\n\nShow all formulas in LaTeX."),

            new(4, "Complete Plan", "Final Review",
                null,
                ExperimentSystemPrompt,
                "Compile a complete, formal physics experiment design document from all the work done:\n\n{previous_steps}\n\nFormat as a professional experiment design with these sections:\n# {project_title}\n\n## 1. Research Question & Hypothesis\n## 2. Variables (table format)\n## 3. Apparatus & Equipment\n## 4. Procedure\n## 5. Risk Assessment\n## 6. Data Collection Plan (include blank data table)\n## 7. Analysis Method\n## 8. Error Budget\n## 9. Expected Results & Contingencies\n\nMake this a complete, self-contained document. Use LaTeX for all equations. Use proper SI units throughout. Include a timeline estimate.",
                IsAutoGenerate: true),
        });

    private static ToolDefinition ReportWriter() => new(
        "ReportWriter", "Report Writer", "\U0001F4DD",
        "Write a structured physics research report section by section with proper formatting and citations.",
        "#4c6ef5",
        new StepDefinition[]
        {
            new(0, "Setup", "Report Details",
                "Enter your report title, authors, and a brief summary of what the report covers (key findings, methods used)...",
                ReportSystemPrompt,
                "The student is starting a physics research report.\n\nReport details:\n{input}\n\nBased on this information:\n1. Confirm the report title and suggest improvements if needed\n2. Identify the physics domain and key topics\n3. Outline the recommended report structure\n4. Note what information will be needed for each section\n\nKeep this brief and organized."),

            new(1, "Abstract", "Abstract Notes",
                "Summarize your key findings, methods, and conclusions in a few sentences...",
                ReportSystemPrompt,
                "Report context:\n{previous_steps}\n\nStudent's notes for abstract:\n{input}\n\nWrite a professional physics abstract (150-250 words):\n- State the purpose of the study\n- Describe the method briefly\n- Present the key quantitative results with uncertainties\n- State the main conclusion\n- Use past tense for completed work\n- Include key numerical values with units\n\nUse LaTeX for any equations or values with units."),

            new(2, "Introduction", "Background & Context",
                "What is the physics context? Why is this research important? What background should the reader know?",
                ReportSystemPrompt,
                "Report context:\n{previous_steps}\n\nStudent's introduction notes:\n{input}\n\nWrite a comprehensive Introduction section:\n1. Open with the broader physics context\n2. Review relevant prior work and established theory\n3. Identify the gap or question this work addresses\n4. State the specific objectives of this study\n5. Briefly outline the approach taken\n6. End with a statement of what the report will demonstrate\n\nUse formal academic tone. Include relevant equations with derivations. Cite fundamental physics principles."),

            new(3, "Theory", "Theoretical Framework",
                "What theoretical framework applies? Key equations, derivations, physical principles...",
                ReportSystemPrompt,
                "Report context:\n{previous_steps}\n\nStudent's theory notes:\n{input}\n\nWrite a comprehensive Theory section:\n1. Start from fundamental principles (Newton's laws, Maxwell's equations, Schrödinger equation, etc.)\n2. Derive all key equations step by step — show every important step\n3. Define all symbols when first introduced\n4. Explain the physical meaning of each equation\n5. State approximations and their validity conditions\n6. Connect the theory to the experimental setup\n7. Derive the final working equation that will be used for analysis\n\nUse LaTeX for all equations: display equations with $$...$$ and inline with $...$. Number important equations."),

            new(4, "Method & Results", "Experimental Details",
                "Describe your experimental method, apparatus, data collected, and results...",
                ReportSystemPrompt,
                "Report context:\n{previous_steps}\n\nStudent's method and results notes:\n{input}\n\nWrite combined Method and Results sections:\n\n**Method:**\n1. Describe the experimental apparatus with specifications\n2. Detail the step-by-step procedure\n3. Explain calibration procedures\n4. State how many measurements were taken and why\n\n**Results:**\n1. Present data in well-formatted tables with headers, units, and uncertainties\n2. Describe observed trends in the data\n3. Include calculations of derived quantities\n4. Show plots/graphs descriptions (axes labels, units, best-fit lines)\n5. Quote final values with appropriate significant figures and uncertainties\n\nUse LaTeX for all values, units, and equations."),

            new(5, "Discussion", "Analysis & Interpretation",
                "What do your results mean? How do they compare to theory? What are sources of error?",
                ReportSystemPrompt,
                "Report context:\n{previous_steps}\n\nStudent's discussion notes:\n{input}\n\nWrite a thorough Discussion section:\n1. Compare experimental results with theoretical predictions — calculate percentage error\n2. Discuss whether the hypothesis was supported\n3. Analyze sources of systematic and random error\n4. Assess the significance of uncertainties\n5. Discuss any anomalous results and possible explanations\n6. Compare with results from published literature if applicable\n7. Suggest specific improvements for future work\n8. Discuss the broader implications of the findings\n\nBe critical and analytical. Use LaTeX for all calculations."),

            new(6, "Conclusion", "Summary",
                null,
                ReportSystemPrompt,
                "Compile a professional Conclusion section based on the entire report:\n\n{previous_steps}\n\nWrite a concise Conclusion that:\n1. Restates the aim of the experiment\n2. Summarizes the key quantitative results with uncertainties\n3. States whether the hypothesis was confirmed or refuted\n4. Highlights the most important finding\n5. Suggests 2-3 specific directions for future investigation\n\nKeep it concise (200-350 words). No new information — only synthesize what was covered.",
                IsAutoGenerate: true),
        });

    private static ToolDefinition DataAnalysis() => new(
        "DataAnalysis", "Data Analysis", "\U0001F4CA",
        "Get help analyzing experimental data: uncertainty propagation, curve fitting, and statistical interpretation.",
        "#f59f00",
        new StepDefinition[]
        {
            new(0, "Data Input", "Your Data",
                "Paste your experimental data (as a table or comma-separated values), describe what was measured, units, and what you want to determine...",
                DataAnalysisSystemPrompt,
                "The student needs help analyzing experimental physics data.\n\nData and context:\n{input}\n\nProvide an initial data assessment:\n1. **Data Summary** — identify the variables, units, number of data points\n2. **Quick Statistics** — calculate mean, standard deviation, min, max for each measured quantity\n3. **Data Quality** — identify any outliers, missing values, or suspicious entries\n4. **Unit Check** — verify dimensional consistency\n5. **Suggested Analysis** — based on the physics context, recommend:\n   - Appropriate graph type (linear, log, semi-log)\n   - Whether linearization is needed and how\n   - Expected mathematical relationship\n   - Statistical tests to apply\n\nShow all calculations using LaTeX."),

            new(1, "Analysis", "Analysis Goals",
                "What specific analysis do you need? (e.g., find the gradient, propagate uncertainties, fit a curve, test a hypothesis)...",
                DataAnalysisSystemPrompt,
                "Data context:\n{previous_steps}\n\nStudent's analysis request:\n{input}\n\nPerform a detailed analysis:\n1. **Calculations** — show every step with proper uncertainty propagation\n   - Use $$\\delta f = \\sqrt{{\\sum_i \\left(\\frac{{\\partial f}}{{\\partial x_i}}\\right)^2 (\\delta x_i)^2}}$$ where applicable\n2. **Curve Fitting** — if applicable, show the least-squares method\n   - Report gradient, intercept, and their uncertainties\n   - Calculate $R^2$ or $\\chi^2$ as appropriate\n3. **Results Table** — summarize all derived quantities with uncertainties\n4. **Graph Description** — describe what the graph should look like:\n   - Axis labels with units\n   - Data points with error bars\n   - Best-fit line equation\n5. **Dimensional Verification** — confirm final answer has correct units\n\nUse LaTeX for all equations and calculations."),

            new(2, "Interpretation", "Your Interpretation",
                "What do you think the results mean? What trend did you expect? Any surprises?",
                DataAnalysisSystemPrompt,
                "Full analysis context:\n{previous_steps}\n\nStudent's interpretation:\n{input}\n\nProvide a comprehensive interpretation:\n1. **Physical Meaning** — what do the numbers mean in physics terms?\n2. **Comparison with Theory** — does the result agree? Calculate percentage discrepancy\n3. **Statistical Significance** — is the result statistically meaningful?\n   - Is the theoretical value within the uncertainty range?\n   - What confidence level?\n4. **Error Assessment** — which error source dominates? How could it be reduced?\n5. **Conclusions** — what can be confidently stated from this data?\n6. **Recommendations** — specific suggestions for improving the experiment\n\nBe honest about limitations. Use LaTeX throughout."),
        });

    private static ToolDefinition ProblemSolver() => new(
        "ProblemSolver", "Problem Solver", "\U0001F9E9",
        "Get step-by-step solutions to physics problems with dimensional analysis, or use hint mode for guided learning.",
        "#e03131",
        new StepDefinition[]
        {
            new(0, "Problem", "Physics Problem",
                "Enter or describe the physics problem you want to solve. Include all given values with units...",
                ProblemSolverSystemPrompt,
                "Physics problem to solve:\n{input}\n\nBefore solving, set up the problem:\n1. **Read & Understand** — restate the problem in your own words\n2. **Identify** — list all known quantities with units and the unknown(s)\n3. **Diagram** — describe the physical setup (what a diagram would show)\n4. **Physics Principles** — identify which laws/equations apply and why\n5. **Strategy** — outline the solution approach before calculating\n\nDo NOT solve yet — just set up the framework. Use LaTeX for all quantities."),

            new(1, "Solution", "Solution Mode",
                "Type 'solve' for a complete solution, 'hint' for a progressive hint, or ask a specific question about the problem...",
                ProblemSolverSystemPrompt,
                "Problem setup:\n{previous_steps}\n\nStudent's request: {input}\n\nIf the student asked for a FULL SOLUTION:\nProvide a complete, step-by-step solution:\n1. Start from fundamental principles\n2. Show EVERY algebraic step — do not skip\n3. Carry units through every calculation (dimensional analysis)\n4. Box the final answer: $$\\boxed{{answer}}$$\n5. Verify: check units, check limiting cases, estimate if the magnitude is reasonable\n6. Discuss the physics: what does this result tell us?\n\nIf the student asked for a HINT:\nGive ONE hint only — the next logical step they should think about. Ask a guiding question. Do NOT give the answer.\n\nIf the student asked a SPECIFIC QUESTION:\nAnswer that question only, relating it back to the problem.\n\nUse LaTeX for ALL equations and calculations."),
        });

    private static ToolDefinition ConceptExplorer() => new(
        "ConceptExplorer", "Concept Explorer", "\U0001F30C",
        "Deep-dive into any physics concept: prerequisites, theory, equations, intuition, connections, and practice.",
        "#9c36b5",
        new StepDefinition[]
        {
            new(0, "Topic", "Physics Concept",
                "Enter a physics concept to explore (e.g., 'Angular momentum', 'Electromagnetic induction', 'Quantum tunneling')...",
                ConceptExplorerSystemPrompt,
                "The student wants to deeply explore this physics concept:\n{input}\n\nProvide an initial concept map:\n1. **Definition** — precise, formal definition\n2. **Prerequisites** — what concepts the student should understand first\n3. **Historical Context** — who discovered it, when, and why it matters\n4. **Key Equations** — the fundamental mathematical formulation with derivation from first principles\n5. **Physical Intuition** — explain it like you're talking to someone who understands math but not the physics\n6. **Common Misconceptions** — what students often get wrong and why\n\nUse LaTeX for all equations."),

            new(1, "Deep Dive", "What to Explore",
                "What aspect would you like to explore deeper? (e.g., 'derive from first principles', 'show worked examples', 'connections to other topics', 'real-world applications', 'practice problems')...",
                ConceptExplorerSystemPrompt,
                "Concept context:\n{previous_steps}\n\nStudent wants to explore:\n{input}\n\nProvide a deep exploration:\n1. If they want **derivations** — derive from fundamental axioms, show every step\n2. If they want **examples** — provide 3 worked examples of increasing difficulty\n3. If they want **connections** — map relationships to other physics domains\n4. If they want **applications** — real-world and research applications with specifics\n5. If they want **practice** — generate 3-5 practice problems (don't solve them) with difficulty ratings\n\nRegardless of focus:\n- Include relevant diagrams (describe them textually)\n- Reference important experiments that demonstrated the concept\n- Note any open questions or cutting-edge research\n- Connect to both classical and quantum perspectives where relevant\n\nUse LaTeX extensively. Be thorough — this is a deep dive."),
        });

    private const string ExperimentSystemPrompt = """
        You are an expert physics experiment design consultant. You help students and researchers design rigorous,
        reproducible physics experiments. You understand laboratory techniques, measurement theory, error analysis,
        and safety protocols across all physics domains. Always use proper SI units, significant figures, and LaTeX
        notation for equations (inline $...$ and display $$...$$). Be thorough but clear.
        """;

    private const string ReportSystemPrompt = """
        You are an expert physics research report writer and academic writing consultant. You help students write
        publication-quality physics reports following standard academic conventions. You understand APS/AIP style,
        proper use of LaTeX equations, citation formatting, and scientific writing best practices. Write in formal
        academic tone with precision. Use LaTeX notation: inline $...$ and display $$...$$.
        """;

    private const string DataAnalysisSystemPrompt = """
        You are an expert physics data analysis consultant. You help students analyze experimental data using
        proper statistical methods, uncertainty propagation, curve fitting, and dimensional analysis. You are
        meticulous about significant figures, units, and error reporting. Show all calculations step by step.
        Use LaTeX notation: inline $...$ and display $$...$$. Present data in clear tables.
        """;

    private const string ProblemSolverSystemPrompt = """
        You are an expert physics problem solver and tutor. You help students solve physics problems using
        systematic approaches: identify knowns/unknowns, draw diagrams, select principles, solve symbolically
        first then numerically, verify with dimensional analysis and limiting cases. You can work in hint mode
        (giving one hint at a time) or full solution mode. Use LaTeX: inline $...$ and display $$...$$.
        Always carry units through calculations.
        """;

    private const string ConceptExplorerSystemPrompt = """
        You are an expert physics educator who can explain concepts at any level from introductory to graduate.
        You build understanding from first principles, connect concepts across domains, debunk misconceptions,
        and inspire curiosity. You balance mathematical rigor with physical intuition. You know the history of
        physics and current research frontiers. Use LaTeX: inline $...$ and display $$...$$.
        """;
}
