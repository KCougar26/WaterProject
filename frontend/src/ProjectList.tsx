import { useEffect, useState } from 'react';

// 1. Define the shape of your data
interface Project {
    id: number; // or string, depending on your API
    projectName: string;
    projectType: string;
    projectRegionalProgram: string;
    projectImpact: number;
    projectPhase: string;
    projectFunctionalityStatus: string;
}

function ProjectList() {
    // 2. State initialization looks good!
    const [projects, setProjects] = useState<Project[]>([]);

    useEffect(() => {
        const fetchProjects = async () => {
            try {
                const response = await fetch('http://localhost:5000/Water/AllProjects');
                if (!response.ok) throw new Error('Network response was not ok');
                const data = await response.json();
                setProjects(data);
            } catch (error) {
                console.error("Failed to fetch projects:", error);
            }
        };

        fetchProjects();
    }, []);

    return (
        <>
            <h1>Water Projects</h1>
            <br />
            {projects.map((p) => (
                // 3. Added unique key and changed id to className
                <div key={p.id} className="project-card">
                    <h3>{p.projectName}</h3>
                    <ul>
                        <li>Project Type: {p.projectType}</li>
                        <li>Regional Program: {p.projectRegionalProgram}</li>
                        <li>Impact: {p.projectImpact} Individuals Served</li>
                        <li>Phase: {p.projectPhase}</li>
                        <li>Functionality Status: {p.projectFunctionalityStatus}</li>
                    </ul>
                </div>
            ))}
        </>
    );
}

export default ProjectList;