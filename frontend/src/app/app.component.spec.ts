import { TestBed } from '@angular/core/testing';
import { of } from 'rxjs';

import { AppComponent } from './app.component';
import { MarcasService } from './services/marcas.service';
import { UsuariosService } from './services/usuarios.service';

describe('AppComponent', () => {
  beforeEach(async () => {
    const usuariosServiceMock = {
      listar: () => of([]),
      criar: () => of(null),
      atualizar: () => of(null),
      atualizarSituacao: () => of(null),
      excluir: () => of(null)
    };

    const marcasServiceMock = {
      listar: () => of([]),
      criar: () => of(null),
      atualizar: () => of(null),
      excluir: () => of(null)
    };

    await TestBed.configureTestingModule({
      imports: [AppComponent],
      providers: [
        { provide: UsuariosService, useValue: usuariosServiceMock },
        { provide: MarcasService, useValue: marcasServiceMock }
      ]
    }).compileComponents();
  });

  it('should create the app', () => {
    const fixture = TestBed.createComponent(AppComponent);
    const app = fixture.componentInstance;
    expect(app).toBeTruthy();
  });
});
