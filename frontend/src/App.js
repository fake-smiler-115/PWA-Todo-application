import logo from "./logo.svg";
import "./App.css";
import { Checkbox, Divider } from "@mui/material";
import { useEffect, useState } from "react";
import { getTodos, toggleTodo } from "./API/todo_api";

const CreateHeader = () => {
  return (
    <div>
      <Divider> Todo Application</Divider>
    </div>
  );
};

const CreateTodo = (name, id, status) => {
  console.log({ id });

  return (
    <div className="todo-class">
      <h1>{name}</h1>
      {status ? (
        <Checkbox onClick={() => toggleTodo(id)} checked>
          {" "}
          toggle
        </Checkbox>
      ) : (
        <Checkbox onClick={() => toggleTodo(id)}> toggle</Checkbox>
      )}
    </div>
  );
};

const ListTodos = () => {
  const [todos, setTodos] = useState([]);

  useEffect(() => {
    const loadTodos = async () => {
      const todos = await getTodos();
      setTodos(todos);
    };
    loadTodos();
  }, []);
  console.log(todos);

  return todos.map((todo) => CreateTodo(todo.name, todo.id, todo.status));
};

function App() {
  return (
    <div>
      <CreateHeader></CreateHeader>
      <ListTodos></ListTodos>
    </div>
  );
}

export default App;
